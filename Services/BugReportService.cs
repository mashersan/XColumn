using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Unicode;
using Microsoft.Web.WebView2.Core;
using Microsoft.Win32;
using XColumn.Helpers;

namespace XColumn.Services
{
    /// <summary>
    /// バグ報告ウィンドウへ MainWindow 側から渡す情報。
    /// </summary>
    /// <param name="ActiveProfile">現在のプロファイル名。</param>
    /// <param name="ColumnCount">カラム数。</param>
    /// <param name="EnabledExtensionCount">有効な拡張機能の数。</param>
    /// <param name="DpiScale">メインウィンドウの DPI スケール（1.0 = 100%）。</param>
    /// <param name="SettingsJson">添付用の設定JSON（ユーザーが添付を選んだ時のみ送信）。</param>
    /// <param name="DomDiagnosticsJson">各カラムのDOM診断結果JSON（ユーザー名はマスク済み）。</param>
    /// <param name="DomSummary">DOM診断の要約（依存セレクタが見つからなかったカラムの一覧）。</param>
    public sealed record BugReportContext(
        string ActiveProfile,
        int ColumnCount,
        int EnabledExtensionCount,
        double DpiScale,
        string SettingsJson,
        string DomDiagnosticsJson,
        string DomSummary);

    /// <summary>
    /// 送信結果。
    /// </summary>
    public enum BugReportResult
    {
        Success,
        NotConfigured,
        CoolDown,
        DailyLimit,
        Duplicate,
        ServerRateLimited,
        Failed
    }

    /// <summary>
    /// バグ報告（環境情報＋ユーザー記入内容）を Discord Webhook へ送信するサービス。
    /// 連投防止のため、送信履歴を %AppData%\XColumn\bugreport_state.json に保存します。
    /// （プロファイルを切り替えても回避できないよう、プロファイル単位ではなくアプリ共通で保持）
    /// </summary>
    public static class BugReportService
    {
        // ===== Constants =====

        /// <summary>前回送信からの最低待機時間。</summary>
        public static readonly TimeSpan CoolDown = TimeSpan.FromMinutes(10);

        /// <summary>24時間あたりの最大送信回数。</summary>
        public const int MaxPerDay = 3;

        /// <summary>問題内容の最小文字数。</summary>
        public const int MinDescriptionLength = 10;

        /// <summary>問題内容の最大文字数（Discord embed の上限に収まるよう制限）。</summary>
        public const int MaxDescriptionLength = 1500;

        /// <summary>再現手順・連絡先の最大文字数（embed field の上限 1024 未満）。</summary>
        public const int MaxStepsLength = 1000;
        public const int MaxContactLength = 100;

        /// <summary>
        /// Webhook URL を格納する埋め込みリソース名。
        /// リポジトリは公開のため、URL はソースに直書きせず gitignore 対象のファイルから埋め込む。
        /// </summary>
        private const string WebhookResourceName = "XColumn.bugreport.webhook";

        private static readonly string StateFilePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "XColumn", "bugreport_state.json");

        private static readonly HttpClient _client = new HttpClient { Timeout = TimeSpan.FromSeconds(20) };

        /// <summary>二重送信防止フラグ（送信処理中は true）。</summary>
        private static int _sending = 0;

        // ===== Public Methods =====

        /// <summary>
        /// 送信先 Webhook が設定されているかどうか。
        /// </summary>
        public static bool IsConfigured => !string.IsNullOrEmpty(LoadWebhookUrl());

        /// <summary>
        /// 現在送信可能かを判定します。送信不可の場合は理由と残り待機時間を返します。
        /// </summary>
        public static (BugReportResult result, TimeSpan wait) CheckRateLimit()
        {
            var state = LoadState();
            var now = DateTime.UtcNow;

            // 24時間以内の履歴のみ数える
            state.SentTimesUtc.RemoveAll(t => now - t > TimeSpan.FromHours(24));

            if (state.SentTimesUtc.Count > 0)
            {
                var last = state.SentTimesUtc.Max();
                var elapsed = now - last;
                if (elapsed < CoolDown)
                    return (BugReportResult.CoolDown, CoolDown - elapsed);
            }

            if (state.SentTimesUtc.Count >= MaxPerDay)
            {
                var oldest = state.SentTimesUtc.Min();
                return (BugReportResult.DailyLimit, TimeSpan.FromHours(24) - (now - oldest));
            }

            return (BugReportResult.Success, TimeSpan.Zero);
        }

        /// <summary>
        /// 環境情報を「項目名 → 値」の一覧として収集します。プレビュー表示と送信の両方で使用します。
        /// </summary>
        public static List<KeyValuePair<string, string>> CollectEnvironment(BugReportContext ctx)
        {
            var list = new List<KeyValuePair<string, string>>();
            void Add(string key, Func<string> getter)
            {
                string value;
                try { value = getter(); }
                catch { value = "Unknown"; }
                list.Add(new(key, value));
            }

            Add("XColumn", () =>
            {
                var ver = Assembly.GetExecutingAssembly().GetName().Version?.ToString(3) ?? "Unknown";
                return $"{ver} ({(IsSelfContainedBuild() ? "Contained" : "FW依存")})";
            });
            Add("OS", GetWindowsVersionString);
            Add(".NET", () => $"{RuntimeInformation.FrameworkDescription} / {RuntimeInformation.ProcessArchitecture}");
            Add("WebView2", () => CoreWebView2Environment.GetAvailableBrowserVersionString() ?? "Not Found");
            Add("CPU", () => $"{GetCpuName()} ({Environment.ProcessorCount} threads)");
            Add("Memory", () =>
            {
                double totalGb = GC.GetGCMemoryInfo().TotalAvailableMemoryBytes / 1024d / 1024d / 1024d;
                double usedMb = Process.GetCurrentProcess().WorkingSet64 / 1024d / 1024d;
                return $"物理 {totalGb:F1} GB / XColumn使用 {usedMb:F0} MB";
            });
            Add("Display", () =>
            {
                var screens = System.Windows.Forms.Screen.AllScreens;
                var parts = screens.Select(s =>
                    $"{s.Bounds.Width}x{s.Bounds.Height}{(s.Primary ? "*" : "")}");
                return $"{screens.Length}台 [{string.Join(", ", parts)}] / DPI {ctx.DpiScale * 100:F0}%";
            });
            Add("Language", () => $"{System.Globalization.CultureInfo.CurrentUICulture.Name}");
            Add("Profile", () => ctx.ActiveProfile);
            Add("Columns", () => ctx.ColumnCount.ToString());
            Add("Extensions", () => ctx.EnabledExtensionCount.ToString());
            Add("Uptime", () =>
            {
                var span = DateTime.Now - Process.GetCurrentProcess().StartTime;
                return $"{(int)span.TotalHours}h {span.Minutes}m";
            });

            return list;
        }

        /// <summary>
        /// バグ報告を送信します。連投制限・重複チェック・二重送信防止を行います。
        /// </summary>
        /// <param name="categoryKey">報告の種類キー（"Bug" / "Request" / "Other"）。</param>
        /// <param name="description">問題の内容（必須）。</param>
        /// <param name="steps">再現手順（任意）。</param>
        /// <param name="contact">連絡先（任意）。</param>
        /// <param name="attachSettings">設定JSONを添付するか。</param>
        /// <param name="attachDom">画面構造(DOM)の診断情報を添付するか。</param>
        /// <param name="ctx">MainWindow から渡された情報。</param>
        public static async Task<(BugReportResult result, TimeSpan wait)> SendAsync(
            string categoryKey, string description, string steps, string contact,
            bool attachSettings, bool attachDom, BugReportContext ctx)
        {
            // 二重送信防止（ボタン連打で並行実行されないように）
            if (Interlocked.Exchange(ref _sending, 1) == 1)
                return (BugReportResult.CoolDown, CoolDown);

            try
            {
                string? webhookUrl = LoadWebhookUrl();
                if (string.IsNullOrEmpty(webhookUrl))
                    return (BugReportResult.NotConfigured, TimeSpan.Zero);

                var (limit, wait) = CheckRateLimit();
                if (limit != BugReportResult.Success)
                    return (limit, wait);

                // 同一内容の再送信を防止
                string hash = ComputeHash(description.Trim() + "\n" + steps.Trim());
                var state = LoadState();
                if (state.LastHash == hash)
                    return (BugReportResult.Duplicate, TimeSpan.Zero);

                // ---- payload 構築 ----
                // 受信側（開発者）向けの表示は日本語で統一
                string categoryLabel = categoryKey switch
                {
                    "Bug" => "不具合",
                    "Request" => "要望",
                    _ => "その他"
                };
                var env = CollectEnvironment(ctx);
                var fields = new JsonArray();
                foreach (var kv in env)
                {
                    fields.Add(new JsonObject
                    {
                        ["name"] = kv.Key,
                        ["value"] = Truncate(kv.Value, 1000),
                        ["inline"] = true
                    });
                }
                if (attachDom && !string.IsNullOrWhiteSpace(ctx.DomSummary))
                {
                    fields.Add(new JsonObject
                    {
                        ["name"] = "DOM診断",
                        ["value"] = Truncate(ctx.DomSummary, 1000),
                        ["inline"] = false
                    });
                }
                if (!string.IsNullOrWhiteSpace(steps))
                {
                    fields.Add(new JsonObject
                    {
                        ["name"] = "再現手順",
                        ["value"] = Truncate(steps.Trim(), MaxStepsLength),
                        ["inline"] = false
                    });
                }
                if (!string.IsNullOrWhiteSpace(contact))
                {
                    fields.Add(new JsonObject
                    {
                        ["name"] = "連絡先",
                        ["value"] = Truncate(contact.Trim(), MaxContactLength),
                        ["inline"] = false
                    });
                }

                var payload = new JsonObject
                {
                    ["username"] = "XColumn Bug Report",
                    // ユーザー入力に @everyone 等が含まれてもメンションを発生させない
                    ["allowed_mentions"] = new JsonObject { ["parse"] = new JsonArray() },
                    ["embeds"] = new JsonArray
                    {
                        new JsonObject
                        {
                            ["title"] = $"[{categoryLabel}] {Truncate(FirstLine(description), 80)}",
                            ["description"] = Truncate(description.Trim(), MaxDescriptionLength),
                            ["color"] = categoryKey == "Bug" ? 0xE74C3C : 0x3498DB,
                            ["fields"] = fields,
                            ["timestamp"] = DateTime.UtcNow.ToString("o")
                        }
                    }
                };

                var jsonOptions = new JsonSerializerOptions
                {
                    Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
                };

                using var form = new MultipartFormDataContent();
                form.Add(new StringContent(payload.ToJsonString(jsonOptions), Encoding.UTF8, "application/json"), "payload_json");

                if (attachSettings && !string.IsNullOrEmpty(ctx.SettingsJson))
                {
                    var fileContent = new ByteArrayContent(Encoding.UTF8.GetBytes(ctx.SettingsJson));
                    fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");
                    form.Add(fileContent, "files[0]", $"XColumn_Settings_{DateTime.Now:yyyyMMdd_HHmmss}.json");
                }

                if (attachDom && !string.IsNullOrEmpty(ctx.DomDiagnosticsJson))
                {
                    var domContent = new ByteArrayContent(Encoding.UTF8.GetBytes(ctx.DomDiagnosticsJson));
                    domContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");
                    form.Add(domContent, "files[1]", $"XColumn_DomDiagnostics_{DateTime.Now:yyyyMMdd_HHmmss}.json");
                }

                // ---- 送信 ----
                using var res = await _client.PostAsync(webhookUrl, form).ConfigureAwait(false);

                if (res.StatusCode == (HttpStatusCode)429)
                {
                    // Discord 側のレート制限
                    return (BugReportResult.ServerRateLimited, TimeSpan.FromMinutes(1));
                }
                if (!res.IsSuccessStatusCode)
                {
                    Logger.Log($"BugReport failed: {(int)res.StatusCode}");
                    return (BugReportResult.Failed, TimeSpan.Zero);
                }

                // ---- 成功時のみ履歴を記録 ----
                state.SentTimesUtc.RemoveAll(t => DateTime.UtcNow - t > TimeSpan.FromHours(24));
                state.SentTimesUtc.Add(DateTime.UtcNow);
                state.LastHash = hash;
                SaveState(state);

                return (BugReportResult.Success, TimeSpan.Zero);
            }
            catch (Exception ex)
            {
                Logger.Log($"BugReport exception: {ex.Message}");
                return (BugReportResult.Failed, TimeSpan.Zero);
            }
            finally
            {
                Interlocked.Exchange(ref _sending, 0);
            }
        }

        // ===== Private Methods =====

        /// <summary>
        /// 埋め込みリソースから Webhook URL を読み込みます。未設定なら null。
        /// </summary>
        private static string? LoadWebhookUrl()
        {
            try
            {
                using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(WebhookResourceName);
                if (stream == null) return null;
                using var reader = new StreamReader(stream);
                string url = reader.ReadToEnd().Trim();
                return url.StartsWith("https://", StringComparison.OrdinalIgnoreCase) ? url : null;
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Windows のバージョン（例: Windows 11 Pro 24H2 (26100.2605)）を取得します。
        /// </summary>
        private static string GetWindowsVersionString()
        {
            using var key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows NT\CurrentVersion");
            if (key == null) return Environment.OSVersion.ToString();

            string product = key.GetValue("ProductName")?.ToString() ?? "Windows";
            string display = key.GetValue("DisplayVersion")?.ToString() ?? "";
            string build = key.GetValue("CurrentBuild")?.ToString() ?? "";
            string ubr = key.GetValue("UBR")?.ToString() ?? "";

            // Windows 11 でも ProductName が "Windows 10" のままなのでビルド番号で補正
            if (int.TryParse(build, out int b) && b >= 22000)
                product = product.Replace("Windows 10", "Windows 11");

            return $"{product} {display} ({build}.{ubr})".Trim();
        }

        /// <summary>
        /// CPU 名をレジストリから取得します。
        /// </summary>
        private static string GetCpuName()
        {
            using var key = Registry.LocalMachine.OpenSubKey(@"HARDWARE\DESCRIPTION\System\CentralProcessor\0");
            return key?.GetValue("ProcessorNameString")?.ToString()?.Trim() ?? "Unknown";
        }

        /// <summary>
        /// 自己完結版ビルドかを判定します（MainWindow.Update.cs の IsSelfContainedBuild と同じ判定）。
        /// </summary>
        private static bool IsSelfContainedBuild()
        {
            var attr = Assembly.GetExecutingAssembly()
                .GetCustomAttributes<AssemblyMetadataAttribute>()
                .FirstOrDefault(a => string.Equals(a.Key, "BuildType", StringComparison.OrdinalIgnoreCase));
            return string.Equals(attr?.Value, "true", StringComparison.OrdinalIgnoreCase);
        }

        private static string ComputeHash(string text)
        {
            byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(text));
            return Convert.ToHexString(bytes);
        }

        private static string Truncate(string s, int max)
            => string.IsNullOrEmpty(s) ? "-" : (s.Length <= max ? s : s.Substring(0, max - 1) + "…");

        private static string FirstLine(string s)
        {
            string t = s.Trim();
            int idx = t.IndexOfAny(new[] { '\r', '\n' });
            return idx >= 0 ? t.Substring(0, idx) : t;
        }

        // ===== State (連投防止用の送信履歴) =====

        private sealed class BugReportState
        {
            public List<DateTime> SentTimesUtc { get; set; } = new();
            public string LastHash { get; set; } = "";
        }

        private static BugReportState LoadState()
        {
            try
            {
                if (File.Exists(StateFilePath))
                {
                    var json = File.ReadAllText(StateFilePath);
                    return JsonSerializer.Deserialize<BugReportState>(json) ?? new BugReportState();
                }
            }
            catch
            {
                // 破損時は初期化
            }
            return new BugReportState();
        }

        private static void SaveState(BugReportState state)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(StateFilePath)!);
                File.WriteAllText(StateFilePath, JsonSerializer.Serialize(state));
            }
            catch (Exception ex)
            {
                Logger.Log($"BugReport state save failed: {ex.Message}");
            }
        }
    }
}
