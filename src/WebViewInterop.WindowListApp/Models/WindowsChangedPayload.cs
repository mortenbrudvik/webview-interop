namespace WebViewInterop.WindowListApp.Models;

public class WindowsChangedPayload
{
    public List<WindowInfo> Windows { get; set; } = [];
    public List<WindowInfo> Added { get; set; } = [];
    public List<WindowInfo> Removed { get; set; } = [];
}
