namespace WebViewInterop.WindowListApp.Models;

public class WindowInfo
{
    public string Handle { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string ClassName { get; set; } = string.Empty;
    public string ProcessName { get; set; } = string.Empty;
    public int ProcessId { get; set; }
    public bool IsVisible { get; set; }
}
