using System.Diagnostics;
using System.Text;
using WebViewInterop.WindowListApp.Models;

namespace WebViewInterop.WindowListApp.Native;

public static class WindowEnumerator
{
    public static List<WindowInfo> GetVisibleWindows()
    {
        var windows = new List<WindowInfo>();

        NativeMethods.EnumWindows((hWnd, _) =>
        {
            if (!NativeMethods.IsWindowVisible(hWnd))
                return true;

            var titleBuilder = new StringBuilder(256);
            NativeMethods.GetWindowText(hWnd, titleBuilder, titleBuilder.Capacity);
            var title = titleBuilder.ToString();

            if (string.IsNullOrWhiteSpace(title))
                return true;

            var classBuilder = new StringBuilder(256);
            NativeMethods.GetClassName(hWnd, classBuilder, classBuilder.Capacity);

            NativeMethods.GetWindowThreadProcessId(hWnd, out var processId);

            var processName = string.Empty;
            try
            {
                var process = Process.GetProcessById((int)processId);
                processName = process.ProcessName;
            }
            catch
            {
                // Process may have exited between enumeration and lookup
            }

            windows.Add(new WindowInfo
            {
                Handle = hWnd.ToInt64().ToString(),
                Title = title,
                ClassName = classBuilder.ToString(),
                ProcessName = processName,
                ProcessId = (int)processId,
                IsVisible = true,
            });

            return true;
        }, IntPtr.Zero);

        return windows;
    }
}
