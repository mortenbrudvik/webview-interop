namespace WebViewInterop.Core.Ipc;

public record IpcResponse(
    string Id,
    string Type,
    bool Success,
    object? Data,
    string? Error
)
{
    public static IpcResponse Ok(string id, object? data) =>
        new(id, "response", true, data, null);

    public static IpcResponse Fail(string id, string error) =>
        new(id, "response", false, null, error);
}
