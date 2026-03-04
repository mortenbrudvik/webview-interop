using System.Text.Json;
using WebViewInterop.Core.Commands;

namespace WebViewInterop.Ipc;

public class CommandDispatcher : ICommandDispatcher
{
    private readonly CommandRegistry _registry;

    public CommandDispatcher(CommandRegistry registry)
    {
        _registry = registry;
    }

    public async Task<object?> DispatchAsync(string command, JsonElement? payload)
    {
        var handler = _registry.GetHandler(command)
            ?? throw new InvalidOperationException($"No handler registered for command '{command}'");

        return await handler.HandleAsync(payload);
    }
}
