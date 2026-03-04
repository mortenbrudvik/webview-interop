using WebViewInterop.Host;
using WebViewInterop.Ipc;
using WebViewInterop.WindowListApp.Handlers;
using WebViewInterop.WindowListApp.Services;

namespace WebViewInterop.WindowListApp;

static class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        var devMode = args.Contains("--dev");

        // Command registry
        var registry = new CommandRegistry();
        registry.Register("get_windows", new GetWindowsHandler());

        // IPC
        var dispatcher = new CommandDispatcher(registry);
        var router = new IpcMessageRouter(dispatcher);

        // UI
        ApplicationConfiguration.Initialize();
        var form = new MainForm(devMode) { Router = router };
        var bridge = new WebView2Bridge(form.WebView, form);
        router.SetBridge(bridge);

        using var monitor = new WindowChangeMonitor(bridge);
        monitor.Start();
        form.FormClosed += (_, _) => monitor.Stop();

        Application.Run(form);
    }
}
