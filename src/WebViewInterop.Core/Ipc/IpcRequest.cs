using System.Text.Json;

namespace WebViewInterop.Core.Ipc;

public record IpcRequest(
    string Id,
    string Type,
    string Command,
    JsonElement? Payload
);
