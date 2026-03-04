using WebViewInterop.Core.Models;

namespace WebViewInterop.Core.Persistence;

public interface ITodoRepository
{
    Task<List<TodoItem>> GetAllAsync();
    Task<TodoItem> AddAsync(TodoItem item);
    Task<TodoItem?> UpdateAsync(TodoItem item);
    Task<bool> DeleteAsync(Guid id);
}
