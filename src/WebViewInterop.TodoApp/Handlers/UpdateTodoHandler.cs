using System.Text.Json;
using WebViewInterop.Core.Commands;
using WebViewInterop.Core.Models;
using WebViewInterop.Core.Persistence;
using WebViewInterop.TodoApp.Commands;

namespace WebViewInterop.TodoApp.Handlers;

public class UpdateTodoHandler : ICommandHandler
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
    };

    private readonly ITodoRepository _repo;

    public UpdateTodoHandler(ITodoRepository repo) => _repo = repo;

    public async Task<object?> HandleAsync(JsonElement? payload)
    {
        var cmd = payload?.Deserialize<UpdateTodoCommand>(JsonOptions)
            ?? throw new ArgumentException("Missing payload for UpdateTodo");

        var item = new TodoItem
        {
            Id = cmd.Id,
            Title = cmd.Title,
            Completed = cmd.Completed,
        };
        return await _repo.UpdateAsync(item);
    }
}
