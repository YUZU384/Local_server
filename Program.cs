namespace Local_server
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new TrayApplicationContext());
        }
    }

    class TrayApplicationContext : ApplicationContext
    {
        private NotifyIcon _notifyIcon;
        private Local_server _mainForm;

        public TrayApplicationContext()
        {
            _notifyIcon = new NotifyIcon
            {
                Icon = SystemIcons.Application,
                Text = "Local Server",
                Visible = true
            };

            var contextMenu = new ContextMenuStrip();
            contextMenu.Items.Add("显示窗口", null, ShowWindow);
            contextMenu.Items.Add("-");
            contextMenu.Items.Add("退出", null, Exit);
            _notifyIcon.ContextMenuStrip = contextMenu;
            _notifyIcon.DoubleClick += (s, e) => ShowWindow();

            // 启动时显示窗口
            ShowWindow();
        }

        private void ShowWindow(object? sender = null, EventArgs? e = null)
        {
            if (_mainForm == null || _mainForm.IsDisposed)
            {
                _mainForm = new Local_server();
                _mainForm.FormClosing += (s, e) =>
                {
                    if (e.CloseReason == CloseReason.UserClosing)
                    {
                        e.Cancel = true;
                        _mainForm.Hide();
                        _notifyIcon.ShowBalloonTip(2000, "Local Server", "程序已最小化到托盘", ToolTipIcon.Info);
                    }
                };
            }

            _mainForm.Show();
            _mainForm.WindowState = FormWindowState.Normal;
            _mainForm.Activate();
        }

        private void Exit(object? sender, EventArgs? e)
        {
            _notifyIcon.Visible = false;
            _notifyIcon.Dispose();

            if (_mainForm != null && !_mainForm.IsDisposed)
            {
                _mainForm.StopServer();  // 调用公开方法
            }

            Application.Exit();
        }
    }
}