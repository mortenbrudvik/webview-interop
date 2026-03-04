using System.Text.Json;
using WebViewInterop.Core.Commands;
using WebViewInterop.WindowListApp.Native;

namespace WebViewInterop.WindowListApp.Handlers;

public class GetWindowsHandler : ICommandHandler
{
    public Task<object?> HandleAsync(JsonElement? payload)
    {
        var windows = WindowEnumerator.GetVisibleWindows();
        return Task.FromResult<object?>(windows);
    }
}
