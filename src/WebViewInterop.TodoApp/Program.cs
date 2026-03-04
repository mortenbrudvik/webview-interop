using WebViewInterop.Core.Persistence;
using WebViewInterop.Host;
using WebViewInterop.Ipc;
using WebViewInterop.Storage;
using WebViewInterop.TodoApp.Handlers;

namespace WebViewInterop.TodoApp;

static class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        var devMode = args.Contains("--dev");

        // Storage
        var dataDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "WebViewInterop");
        var filePath = Path.Combine(dataDir, "todos.json");
        ITodoRepository repo = new JsonFileTodoRepository(filePath);

        // Command registry
        var registry = new CommandRegistry();
        registry.Register("get_todos", new GetTodosHandler(repo));
        registry.Register("add_todo", new AddTodoHandler(repo));
        registry.Register("update_todo", new UpdateTodoHandler(repo));
        registry.Register("delete_todo", new DeleteTodoHandler(repo));

        // IPC
        var dispatcher = new CommandDispatcher(registry);
        var router = new IpcMessageRouter(dispatcher);

        // UI
        ApplicationConfiguration.Initialize();
        var form = new MainForm(devMode) { Router = router };
        var bridge = new WebView2Bridge(form.WebView, form);
        router.SetBridge(bridge);

        Application.Run(form);
    }
}
