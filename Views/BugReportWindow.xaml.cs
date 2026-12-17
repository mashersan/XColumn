using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using XColumn.Services;

namespace XColumn.Views
{
    /// <summary>
    /// バグ報告ウィンドウ。問題内容の入力欄と、送信される環境情報のプレビューを表示し、
    /// BugReportService 経由で送信します。連打・連投は Service 側とUI側の両方で抑止します。
    /// </summary>
    public partial class BugReportWindow : Window
    {
        // ===== Fields =====

        private readonly BugReportContext _context;

        /// <summary>送信処理中フラグ（UI側の二重押し防止）。</summary>
        private bool _isSending = false;

        /// <summary>待機中の残り時間表示を更新するタイマー。</summary>
        /// <summary>直前の送信失敗メッセージ（入力を変更するまで表示し続ける）。</summary>
        private string? _stickyMessage = null;

        /// <summary>同一内容エラー時は、入力を変更するまで送信不可にする。</summary>
        private bool _blockUntilEdit = false;

        private readonly DispatcherTimer _waitTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };

        // ===== Constructor =====

        /// <summary>
        /// ウィンドウを初期化します。
        /// </summary>
        /// <param name="context">MainWindow から渡される環境・設定情報。</param>
        public BugReportWindow(BugReportContext context)
        {
            InitializeComponent();
            _context = context;

            DescriptionBox.MaxLength = BugReportService.MaxDescriptionLength;
            StepsBox.MaxLength = BugReportService.MaxStepsLength;
            ContactBox.MaxLength = BugReportService.MaxContactLength;

            _waitTimer.Tick += (_, _) => UpdateSendState();
            Loaded += BugReportWindow_Loaded;
            Closed += (_, _) => _waitTimer.Stop();
        }

        // ===== Event Handlers =====

        private void BugReportWindow_Loaded(object sender, RoutedEventArgs e)
        {
            // 送信される環境情報をプレビュー表示（何が送られるかをユーザーが確認できるように）
            var sb = new StringBuilder();
            foreach (var kv in BugReportService.CollectEnvironment(_context))
                sb.AppendLine($"{kv.Key}: {kv.Value}");

            // DOM診断の要約（添付ファイルの中身は data-testid やリンク先などの構造情報のみ）
            sb.AppendLine();
            sb.AppendLine($"[{Properties.Resources.BugReport_DomSection}]");
            sb.AppendLine(string.IsNullOrWhiteSpace(_context.DomSummary) ? "-" : _context.DomSummary);
            PreviewBox.Text = sb.ToString();

            // 診断情報が取れなかった場合（Xのカラムが無い等）は添付チェックを無効化
            if (string.IsNullOrEmpty(_context.DomDiagnosticsJson))
            {
                AttachDomCheck.IsChecked = false;
                AttachDomCheck.IsEnabled = false;
            }

            UpdateSendState();
            _waitTimer.Start();
            DescriptionBox.Focus();
        }

        private void Input_TextChanged(object sender, TextChangedEventArgs e)
        {
            _stickyMessage = null;
            _blockUntilEdit = false;
            UpdateSendState();
        }

        /// <summary>
        /// 「送信」ボタンクリック時の処理。
        /// </summary>
        private async void Send_Click(object sender, RoutedEventArgs e)
        {
            if (_isSending) return;
            _isSending = true;
            SetBusy(true);

            try
            {
                string categoryKey = (CategoryCombo.SelectedItem as ComboBoxItem)?.Tag?.ToString() ?? "Other";

                var (result, wait) = await BugReportService.SendAsync(
                    categoryKey,
                    DescriptionBox.Text,
                    StepsBox.Text,
                    ContactBox.Text,
                    AttachSettingsCheck.IsChecked == true,
                    AttachDomCheck.IsChecked == true,
                    _context);

                if (result == BugReportResult.Success)
                {
                    MessageWindow.Show(this,
                        Properties.Resources.BugReport_Msg_Sent,
                        Properties.Resources.Information,
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    Close();
                    return;
                }

                _stickyMessage = GetResultMessage(result, wait);
                _blockUntilEdit = result == BugReportResult.Duplicate;
            }
            finally
            {
                _isSending = false;
                SetBusy(false);
                UpdateSendState();
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        // ===== Private Methods =====

        /// <summary>
        /// 入力内容と連投制限の状態から、送信ボタンの有効/無効と案内文を更新します。
        /// </summary>
        private void UpdateSendState()
        {
            int len = DescriptionBox.Text.Trim().Length;
            CharCountText.Text = $"{len} / {BugReportService.MaxDescriptionLength}";

            if (_isSending) return;

            if (!BugReportService.IsConfigured)
            {
                ShowStatus(Properties.Resources.BugReport_Msg_NotConfigured);
                SendButton.IsEnabled = false;
                _waitTimer.Stop();
                return;
            }

            var (limit, wait) = BugReportService.CheckRateLimit();
            if (limit != BugReportResult.Success)
            {
                ShowStatus(GetResultMessage(limit, wait));
                SendButton.IsEnabled = false;
                return;
            }

            if (len < BugReportService.MinDescriptionLength)
            {
                ShowStatus(string.Format(Properties.Resources.BugReport_Msg_TooShort, BugReportService.MinDescriptionLength));
                SendButton.IsEnabled = false;
                return;
            }

            if (_stickyMessage != null) ShowStatus(_stickyMessage);
            else HideStatus();
            SendButton.IsEnabled = !_blockUntilEdit;
        }

        /// <summary>
        /// 送信結果を表示用メッセージに変換します。
        /// </summary>
        private static string GetResultMessage(BugReportResult result, TimeSpan wait)
        {
            string waitText = wait.TotalMinutes >= 60
                ? $"{(int)wait.TotalHours}h {wait.Minutes}m"
                : $"{(int)wait.TotalMinutes}:{wait.Seconds:D2}";

            return result switch
            {
                BugReportResult.NotConfigured => Properties.Resources.BugReport_Msg_NotConfigured,
                BugReportResult.CoolDown => string.Format(Properties.Resources.BugReport_Msg_CoolDown, waitText),
                BugReportResult.DailyLimit => string.Format(Properties.Resources.BugReport_Msg_DailyLimit, BugReportService.MaxPerDay, waitText),
                BugReportResult.Duplicate => Properties.Resources.BugReport_Msg_Duplicate,
                BugReportResult.ServerRateLimited => Properties.Resources.BugReport_Msg_ServerBusy,
                _ => Properties.Resources.BugReport_Msg_Failed
            };
        }

        private void SetBusy(bool busy)
        {
            SendButton.IsEnabled = !busy;
            SendingRing.IsActive = busy;
            DescriptionBox.IsReadOnly = busy;
            StepsBox.IsReadOnly = busy;
            ContactBox.IsReadOnly = busy;
            CategoryCombo.IsEnabled = !busy;
            AttachSettingsCheck.IsEnabled = !busy;
            AttachDomCheck.IsEnabled = !busy && !string.IsNullOrEmpty(_context.DomDiagnosticsJson);
        }

        private void ShowStatus(string message)
        {
            StatusText.Text = message;
            StatusText.Visibility = Visibility.Visible;
        }

        private void HideStatus()
        {
            StatusText.Visibility = Visibility.Collapsed;
        }
    }
}
