using System.Text.Json;
using WebViewInterop.Core.Commands;
using WebViewInterop.Core.Ipc;

namespace WebViewInterop.Ipc;

public class IpcMessageRouter
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
    };

    private readonly ICommandDispatcher _dispatcher;
    private IIpcBridge? _bridge;

    public IpcMessageRouter(ICommandDispatcher dispatcher)
    {
        _dispatcher = dispatcher;
    }

    public void SetBridge(IIpcBridge bridge)
    {
        _bridge = bridge;
    }

    public async void HandleRawMessage(string json)
    {
        IpcRequest? request = null;
        try
        {
            request = JsonSerializer.Deserialize<IpcRequest>(json, JsonOptions);
            if (request is null || request.Type != "invoke")
                return;

            var result = await _dispatcher.DispatchAsync(request.Command, request.Payload);
            _bridge?.SendResponse(IpcResponse.Ok(request.Id, result));
        }
        catch (Exception ex)
        {
            var id = request?.Id ?? "unknown";
            _bridge?.SendResponse(IpcResponse.Fail(id, ex.Message));
        }
    }
}
