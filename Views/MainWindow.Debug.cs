using System.IO;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Encodings.Web;
using System.Text.Unicode;
using System.Windows;
using Microsoft.Web.WebView2.Core;
using XColumn.Helpers;
using XColumn.Models;
using XColumn.Scripts;
using XColumn.Services;

namespace XColumn.Views
{
    /// <summary>
    /// デバッグ情報の生成・エクスポート機能を提供する分割クラス。
    /// バグ報告用に、現在の環境情報（バージョン・OS・WebView2・各種設定・拡張機能・CSS）を
    /// JSONファイルへ出力します。
    /// </summary>
    public partial class MainWindow
    {
        // ===== Event Handlers =====

        /// <summary>
        /// 「デバッグ情報をエクスポート」メニュークリック時の処理。
        /// 現在の環境情報を収集し、ユーザーが指定したパスへJSONとして書き出します。
        /// </summary>
        private void ExportDebugInfo_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // 1. システム情報の収集
                var appVersion = Assembly.GetExecutingAssembly().GetName().Version?.ToString() ?? "Unknown";
                var osVersion = Environment.OSVersion.ToString();
                string webView2Version;

                try
                {
                    // WebView2ランタイム未インストール時は例外になるため個別にハンドルする
                    webView2Version = CoreWebView2Environment.GetAvailableBrowserVersionString();
                }
                catch
                {
                    webView2Version = "Not Found / Error";
                }

                // 2. 現在の設定値(AppSettings)をメモリ上のUI状態から構築する。
                //    収集ロジックは SaveSettings と共通(CollectCurrentSettings)のため、
                //    設定項目が増えても自動的にエクスポート対象へ反映される。
                var currentSettings = new AppSettings();
                CollectCurrentSettings(currentSettings);

                // 3. エクスポート用オブジェクトの作成
                var exportData = new
                {
                    ExportDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    AppVersion = appVersion,
                    OSVersion = osVersion,
                    WebView2Version = webView2Version,
                    ActiveProfile = _activeProfileName,
                    Settings = currentSettings
                };

                // 4. 保存ダイアログの表示
                var dlg = new Microsoft.Win32.SaveFileDialog
                {
                    FileName = $"XColumn_DebugInfo_{DateTime.Now:yyyyMMdd}.json",
                    DefaultExt = ".json",
                    Filter = "JSON Files (*.json)|*.json|All Files (*.*)|*.*",
                    Title = Properties.Resources.DebugInfo_SaveTitle
                };

                if (dlg.ShowDialog() == true)
                {
                    // 5. JSONシリアライズと保存
                    //    日本語等が \uXXXX へエスケープされ文字化けして見えるのを防ぐため、
                    //    UnicodeRanges.All を許可するエンコーダーを指定する。
                    var options = new JsonSerializerOptions
                    {
                        WriteIndented = true,
                        Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
                    };

                    string jsonString = JsonSerializer.Serialize(exportData, options);
                    File.WriteAllText(dlg.FileName, jsonString);

                    // 6. 完了メッセージの表示
                    MessageWindow.Show(
                        Properties.Resources.Msg_DebugInfoExported,
                        Properties.Resources.Information,
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                // エラーメッセージは多言語リソース化（本文に例外メッセージを差し込む）
                MessageWindow.Show(
                    string.Format(Properties.Resources.Msg_Err_DebugExportFailed, ex.Message),
                    Properties.Resources.Error,
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// 「不具合を報告」メニュークリック時の処理。
        /// 環境情報・DOM診断・（任意添付用の）設定JSONを用意して、バグ報告ウィンドウを表示します。
        /// </summary>
        private async void BugReport_Click(object sender, RoutedEventArgs e)
        {
            // 診断収集中にメニューを連打されても多重に開かないようにする
            if (_isOpeningBugReport) return;
            _isOpeningBugReport = true;

            try
            {
                // ExportDebugInfo_Click と同じく、現在のUI状態から設定値を構築する
                var currentSettings = new AppSettings();
                CollectCurrentSettings(currentSettings);

                var options = new JsonSerializerOptions
                {
                    WriteIndented = true,
                    Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
                };
                string settingsJson = JsonSerializer.Serialize(currentSettings, options);

                double dpiScale = System.Windows.Media.VisualTreeHelper.GetDpi(this).DpiScaleX;

                // 各カラムの画面構造を診断（X側のUI変更でセレクタが外れていないかの調査用）
                var (domJson, domSummary) = await CollectDomDiagnosticsAsync();

                var ctx = new BugReportContext(
                    ActiveProfile: _activeProfileName,
                    ColumnCount: currentSettings.Columns.Count,
                    EnabledExtensionCount: currentSettings.Extensions.Count(x => x.IsEnabled),
                    DpiScale: dpiScale,
                    SettingsJson: settingsJson,
                    DomDiagnosticsJson: domJson,
                    DomSummary: domSummary);

                var dlg = new BugReportWindow(ctx) { Owner = this };
                dlg.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageWindow.Show(
                    string.Format(Properties.Resources.Msg_Err_DebugExportFailed, ex.Message),
                    Properties.Resources.Error,
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            finally
            {
                _isOpeningBugReport = false;
            }
        }

        /// <summary>バグ報告ウィンドウを準備中かどうか（多重起動防止）。</summary>
        private bool _isOpeningBugReport = false;

        /// <summary>
        /// 開いている X のカラム（最大10件）で DOM 診断スクリプトを実行し、
        /// 結果のJSONと要約文字列を返します。休止中・X以外のカラム・3秒以内に応答しなかったカラムはスキップします。
        /// </summary>
        /// <returns>(診断結果JSON, 要約)。対象カラムが無い場合は両方とも空文字。</returns>
        private async Task<(string json, string summary)> CollectDomDiagnosticsAsync()
        {
            // 要約に載せる「XColumnが依存している主要セレクタ」（旧Web版 / 新Web版）
            string[] coreKeys = { "bannerHeader", "primaryColumn", "profileLink", "cellInnerDiv" };
            string[] listKeys = { "editListButton", "membersLink", "backButton" };
            // ※ cpftTimeline / timelineItem は2026/12/20頃にX側で廃止されたため判定に使わない（記録のみ）
            string[] newCoreKeys = { "appFrameNav", "postArticle" };
            string[] newListKeys = { "listInfo", "topChrome" };

            var results = new JsonArray();
            var summary = new List<string>();

            // 対象カラムのスクリプトを並列実行し、全体で最大3秒だけ待つ
            var jobs = new List<(int index, Task<string> task)>();
            int index = 0;
            foreach (var col in Columns.ToList())
            {
                index++;
                if (index > 10) break;

                var core = col.AssociatedWebView?.CoreWebView2;
                if (core == null || col.IsSuspended) continue;

                string src = core.Source ?? "";
                if (!(src.Contains("x.com") || src.Contains("twitter.com"))) continue;

                try
                {
                    jobs.Add((index, core.ExecuteScriptAsync(ScriptDefinitions.ScriptCollectDomDiagnostics)));
                }
                catch (Exception ex)
                {
                    Logger.Log($"[BugReport] DOM diagnostics start failed (col {index}): {ex.Message}");
                }
            }

            if (jobs.Count == 0) return ("", "");
            await Task.WhenAny(Task.WhenAll(jobs.Select(j => j.task)), Task.Delay(3000));

            foreach (var (colIndex, task) in jobs)
            {
                // 時間内に終わらなかった・失敗したカラムはスキップ
                if (task.Status != TaskStatus.RanToCompletion) continue;

                try
                {
                    // スクリプトは JSON.stringify した文字列を返すため、二重にデコードする
                    string? inner = JsonSerializer.Deserialize<string>(task.Result);
                    if (string.IsNullOrEmpty(inner)) continue;

                    var node = JsonNode.Parse(inner)?.AsObject();
                    if (node == null) continue;
                    node["column"] = colIndex;
                    results.Add(node);

                    string url = node["url"]?.ToString() ?? "";
                    var checks = node["checks"]?.AsObject();
                    int CountOf(string key) =>
                        checks?[key] is JsonValue v && v.TryGetValue<int>(out int n) ? n : -1;

                    // 新Web版かどうか（data-app-frame の有無で判定）
                    bool isNewUi = CountOf("appFrame") > 0;
                    string uiLabel = isNewUi ? "新UI" : "旧UI";
                    string bodyClass = node["bodyClass"]?.ToString() ?? "";

                    // 投稿画面などはタイムラインが無いため判定を省略
                    if (url.Contains("/compose/") || url.Contains("/status/") || url.Contains("/settings"))
                    {
                        summary.Add($"#{colIndex} [{uiLabel}] {url}: 判定対象外のページ");
                        continue;
                    }

                    // 0件だった依存セレクタを要約に載せる（リストページではリスト用セレクタも確認）
                    bool isList = url.Contains("/lists/");
                    var keys = isNewUi
                        ? (isList ? newCoreKeys.Concat(newListKeys) : newCoreKeys)
                        : (isList ? coreKeys.Concat(listKeys) : coreKeys);
                    var missing = keys.Where(k => CountOf(k) == 0).ToList();

                    // XColumnのCSSが注入・適用されているか（rules: -1 = 未注入または無効）
                    var xcStyle = node["xcolumnStyle"]?.AsObject();
                    bool stylePresent = xcStyle?["present"] is JsonValue sp && sp.TryGetValue<bool>(out bool spv) && spv;
                    int styleRules = xcStyle?["rules"] is JsonValue sr && sr.TryGetValue<int>(out int srv) ? srv : -1;
                    string cssLabel = !stylePresent ? "CSS:無し" : (styleRules > 0 ? $"CSS:{styleRules}件" : "CSS:無効");

                    string head = $"#{colIndex} [{uiLabel}] {url} (body: {bodyClass}, {cssLabel})";
                    summary.Add(missing.Count == 0
                        ? $"{head}: OK"
                        : $"{head}: 未検出 = {string.Join(", ", missing)}");
                }
                catch (Exception ex)
                {
                    Logger.Log($"[BugReport] DOM diagnostics parse failed (col {colIndex}): {ex.Message}");
                }
            }

            if (results.Count == 0) return ("", "");

            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
            };
            return (results.ToJsonString(options), string.Join("\n", summary));
        }
    }
}
