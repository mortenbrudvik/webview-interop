using System.Text.Json;

namespace WebViewInterop.Core.Commands;

public interface ICommandDispatcher
{
    Task<object?> DispatchAsync(string command, JsonElement? payload);
}
