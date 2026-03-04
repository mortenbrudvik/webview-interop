namespace WebViewInterop.Core.Ipc;

public record IpcEvent(
    string Type,
    string Event,
    object? Payload
)
{
    public static IpcEvent Create(string eventName, object? payload) =>
        new("event", eventName, payload);
}
