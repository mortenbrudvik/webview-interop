using System.Text.Json;
using WebViewInterop.Core.Models;
using WebViewInterop.Core.Persistence;

namespace WebViewInterop.Storage;

public class JsonFileTodoRepository : ITodoRepository
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true,
    };

    private readonly string _filePath;
    private readonly SemaphoreSlim _lock = new(1, 1);
    private List<TodoItem>? _cache;

    public JsonFileTodoRepository(string filePath)
    {
        _filePath = filePath;
        var dir = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(dir))
            Directory.CreateDirectory(dir);
    }

    public async Task<List<TodoItem>> GetAllAsync()
    {
        await _lock.WaitAsync();
        try
        {
            await EnsureCacheLoadedAsync();
            return _cache!.ToList();
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task<TodoItem> AddAsync(TodoItem item)
    {
        await _lock.WaitAsync();
        try
        {
            await EnsureCacheLoadedAsync();
            _cache!.Add(item);
            await SaveAsync();
            return item;
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task<TodoItem?> UpdateAsync(TodoItem item)
    {
        await _lock.WaitAsync();
        try
        {
            await EnsureCacheLoadedAsync();
            var index = _cache!.FindIndex(t => t.Id == item.Id);
            if (index < 0) return null;

            _cache[index] = item;
            await SaveAsync();
            return item;
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        await _lock.WaitAsync();
        try
        {
            await EnsureCacheLoadedAsync();
            var removed = _cache!.RemoveAll(t => t.Id == id);
            if (removed == 0) return false;

            await SaveAsync();
            return true;
        }
        finally
        {
            _lock.Release();
        }
    }

    private async Task EnsureCacheLoadedAsync()
    {
        if (_cache is not null) return;

        if (File.Exists(_filePath))
        {
            var json = await File.ReadAllTextAsync(_filePath);
            _cache = JsonSerializer.Deserialize<List<TodoItem>>(json, JsonOptions) ?? [];
        }
        else
        {
            _cache = [];
        }
    }

    private async Task SaveAsync()
    {
        var json = JsonSerializer.Serialize(_cache, JsonOptions);
        await File.WriteAllTextAsync(_filePath, json);
    }
}
