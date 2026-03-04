using System.Text.Json;
using WebViewInterop.Core.Commands;
using WebViewInterop.Core.Models;
using WebViewInterop.Core.Persistence;
using WebViewInterop.TodoApp.Commands;

namespace WebViewInterop.TodoApp.Handlers;

public class AddTodoHandler : ICommandHandler
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
    };

    private readonly ITodoRepository _repo;

    public AddTodoHandler(ITodoRepository repo) => _repo = repo;

    public async Task<object?> HandleAsync(JsonElement? payload)
    {
        var cmd = payload?.Deserialize<AddTodoCommand>(JsonOptions)
            ?? throw new ArgumentException("Missing payload for AddTodo");

        var item = new TodoItem { Title = cmd.Title };
        return await _repo.AddAsync(item);
    }
}
