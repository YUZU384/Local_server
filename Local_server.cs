using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Local_server
{
    public partial class Local_server : Form
    {
        private WebApplication? _app;
        private CancellationTokenSource? _cts;
        public Local_server() => InitializeComponent();

        public void StopServer()
        {
            if (_cts != null)
            {
                _cts.Cancel();
                _cts.Dispose();
                _cts = null;
            }
        }

        private void TextBox1_DoubleClick(object sender, EventArgs e)
        {
            var folderDialog = new FolderBrowserDialog() { Description = "选择文件路径", };//设置对话框的描述
            if (folderDialog.ShowDialog() == DialogResult.OK)
                textBox1.Text = folderDialog.SelectedPath;
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            if (button1.Text == "run")
            {
                if (textBox1.Text == "" | textBox2 .Text == "") { return; }
                var builder = WebApplication.CreateBuilder();
                builder.Services.AddLogging(l =>l.AddProvider(new TextBoxLoggerProvider(textBox3)));
                builder.WebHost.UseUrls($"http://0.0.0.0:{textBox2.Text}");

                _app = builder.Build();
                _app.UseFileServer(new FileServerOptions{
                    FileProvider = new PhysicalFileProvider(textBox1.Text),
                    EnableDefaultFiles = true
                });

                _cts = new CancellationTokenSource();
                _ = _app.RunAsync(_cts.Token);
                button1.Text = "stop";
            }
            else if (button1.Text == "stop")
            {
                StopServer();
                button1.Text = "run";
            }
        }
    }


    // 日志提供器
    class TextBoxLoggerProvider(TextBox textBox) : ILoggerProvider
    {
        public ILogger CreateLogger(string categoryName) => new TextBoxLogger(textBox);
        public void Dispose() { }
    }

    // 日志器
    class TextBoxLogger(TextBox _textBox) : ILogger
    {
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state,
            Exception? exception, Func<TState, Exception?, string> formatter) where TState : notnull
        {
            var msg = $"[{DateTime.Now:HH:mm:ss}] {formatter(state, exception)}";
            if (_textBox.InvokeRequired)
                _textBox.Invoke(() => AppendLog(msg));
            else
                AppendLog(msg);
        }

        void AppendLog(string message)
        {
            _textBox.AppendText(message + Environment.NewLine);
            if (_textBox.Lines.Length > 1000)
                _textBox.Lines = _textBox.Lines.Skip(500).ToArray();
            _textBox.ScrollToCaret();
        }
    }
}