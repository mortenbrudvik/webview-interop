using System.Text.Json;

namespace WebViewInterop.Core.Commands;

public interface ICommandHandler
{
    Task<object?> HandleAsync(JsonElement? payload);
}
