using System.Text.Json;
using WebViewInterop.Core.Commands;
using WebViewInterop.Core.Persistence;
using WebViewInterop.TodoApp.Commands;

namespace WebViewInterop.TodoApp.Handlers;

public class DeleteTodoHandler : ICommandHandler
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
    };

    private readonly ITodoRepository _repo;

    public DeleteTodoHandler(ITodoRepository repo) => _repo = repo;

    public async Task<object?> HandleAsync(JsonElement? payload)
    {
        var cmd = payload?.Deserialize<DeleteTodoCommand>(JsonOptions)
            ?? throw new ArgumentException("Missing payload for DeleteTodo");

        return await _repo.DeleteAsync(cmd.Id);
    }
}
