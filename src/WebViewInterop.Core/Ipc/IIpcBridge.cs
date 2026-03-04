namespace WebViewInterop.Core.Ipc;

public interface IIpcBridge
{
    void SendResponse(IpcResponse response);
    void SendEvent(IpcEvent evt);
}
