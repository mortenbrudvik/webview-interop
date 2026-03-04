using System.Text.Json;
using WebViewInterop.Core.Commands;
using WebViewInterop.Core.Persistence;

namespace WebViewInterop.TodoApp.Handlers;

public class GetTodosHandler : ICommandHandler
{
    private readonly ITodoRepository _repo;

    public GetTodosHandler(ITodoRepository repo) => _repo = repo;

    public async Task<object?> HandleAsync(JsonElement? payload)
    {
        return await _repo.GetAllAsync();
    }
}
