using WebViewInterop.Core.Ipc;
using WebViewInterop.WindowListApp.Models;
using WebViewInterop.WindowListApp.Native;

namespace WebViewInterop.WindowListApp.Services;

public sealed class WindowChangeMonitor : IDisposable
{
    private readonly IIpcBridge _bridge;
    private readonly TimeSpan _interval;
    private System.Threading.Timer? _timer;
    private Dictionary<string, WindowInfo> _previousSnapshot = new();
    private int _isRunning;

    public WindowChangeMonitor(IIpcBridge bridge, TimeSpan? interval = null)
    {
        _bridge = bridge;
        _interval = interval ?? TimeSpan.FromSeconds(2);
    }

    public void Start()
    {
        // Capture initial snapshot without sending an event
        var windows = WindowEnumerator.GetVisibleWindows();
        _previousSnapshot = windows.ToDictionary(w => w.Handle);

        _timer = new System.Threading.Timer(OnTick, null, _interval, _interval);
    }

    public void Stop()
    {
        _timer?.Change(Timeout.Infinite, Timeout.Infinite);
    }

    private void OnTick(object? state)
    {
        // Reentrancy guard
        if (Interlocked.CompareExchange(ref _isRunning, 1, 0) != 0)
            return;

        try
        {
            var current = WindowEnumerator.GetVisibleWindows();
            var currentByHandle = current.ToDictionary(w => w.Handle);

            var currentHandles = new HashSet<string>(currentByHandle.Keys);
            var previousHandles = new HashSet<string>(_previousSnapshot.Keys);

            var addedHandles = currentHandles.Except(previousHandles).ToList();
            var removedHandles = previousHandles.Except(currentHandles).ToList();

            if (addedHandles.Count == 0 && removedHandles.Count == 0)
                return;

            var payload = new WindowsChangedPayload
            {
                Windows = current,
                Added = addedHandles.Select(h => currentByHandle[h]).ToList(),
                Removed = removedHandles.Select(h => _previousSnapshot[h]).ToList(),
            };

            _previousSnapshot = currentByHandle;

            var evt = IpcEvent.Create("windows_changed", payload);
            _bridge.SendEvent(evt);
        }
        catch
        {
            // Swallow errors from enumeration or sending — timer will retry next tick
        }
        finally
        {
            Interlocked.Exchange(ref _isRunning, 0);
        }
    }

    public void Dispose()
    {
        _timer?.Dispose();
    }
}
