using System.Text.Json;
using Microsoft.Web.WebView2.WinForms;
using WebViewInterop.Core.Ipc;

namespace WebViewInterop.Host;

public class WebView2Bridge : IIpcBridge
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    };

    private readonly WebView2 _webView;
    private readonly Control _uiControl;

    public WebView2Bridge(WebView2 webView, Control uiControl)
    {
        _webView = webView;
        _uiControl = uiControl;
    }

    public void SendResponse(IpcResponse response)
    {
        var json = JsonSerializer.Serialize(response, JsonOptions);
        PostMessage(json);
    }

    public void SendEvent(IpcEvent evt)
    {
        var json = JsonSerializer.Serialize(evt, JsonOptions);
        PostMessage(json);
    }

    private void PostMessage(string json)
    {
        if (_uiControl.InvokeRequired)
        {
            _uiControl.BeginInvoke(() => PostMessageCore(json));
        }
        else
        {
            PostMessageCore(json);
        }
    }

    private void PostMessageCore(string json)
    {
        if (_webView.CoreWebView2 is not null)
        {
            _webView.CoreWebView2.PostWebMessageAsJson(json);
        }
    }
}
