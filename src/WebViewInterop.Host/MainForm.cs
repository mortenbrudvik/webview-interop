using System.ComponentModel;
using Microsoft.Web.WebView2.WinForms;
using WebViewInterop.Ipc;

namespace WebViewInterop.Host;

public class MainForm : Form
{
    private readonly WebView2 _webView;
    private readonly bool _devMode;
    private readonly string _devServerUrl;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public IpcMessageRouter? Router { get; set; }

    public WebView2 WebView => _webView;

    public MainForm(bool devMode = false, string devServerUrl = "http://localhost:5173")
    {
        _devMode = devMode;
        _devServerUrl = devServerUrl;

        Text = "WebView Interop";
        Width = 900;
        Height = 700;
        StartPosition = FormStartPosition.CenterScreen;

        _webView = new WebView2
        {
            Dock = DockStyle.Fill,
        };
        Controls.Add(_webView);
    }

    protected override async void OnLoad(EventArgs e)
    {
        base.OnLoad(e);

        await _webView.EnsureCoreWebView2Async();

        _webView.CoreWebView2.WebMessageReceived += (_, args) =>
        {
            Router?.HandleRawMessage(args.WebMessageAsJson);
        };

        if (_devMode)
        {
            _webView.CoreWebView2.Navigate(_devServerUrl);
        }
        else
        {
            var wwwroot = Path.Combine(AppContext.BaseDirectory, "wwwroot");
            _webView.CoreWebView2.SetVirtualHostNameToFolderMapping(
                "app.local", wwwroot,
                Microsoft.Web.WebView2.Core.CoreWebView2HostResourceAccessKind.Allow);
            _webView.CoreWebView2.Navigate("https://app.local/index.html");
        }
    }
}
