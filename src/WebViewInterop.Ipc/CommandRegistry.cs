using WebViewInterop.Core.Commands;

namespace WebViewInterop.Ipc;

public class CommandRegistry
{
    private readonly Dictionary<string, ICommandHandler> _handlers = new(StringComparer.OrdinalIgnoreCase);

    public void Register(string command, ICommandHandler handler)
    {
        _handlers[command] = handler;
    }

    public ICommandHandler? GetHandler(string command)
    {
        _handlers.TryGetValue(command, out var handler);
        return handler;
    }
}
