using System.Text.Json;
using System.Text.Json.Serialization;
using OnlineAuction.Api.Models;

namespace OnlineAuction.Api.Storage;

/// <summary>Запасне сховище в локальному JSON-файлі (для розробки без MongoDB).</summary>
public class JsonFileRepository<T> : IRepository<T> where T : class, IEntity
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly string _filePath;
    private readonly object _lock = new();
    private readonly List<T> _items;

    public JsonFileRepository(string filePath)
    {
        _filePath = filePath;
        Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);
        _items = Load();
    }

    private List<T> Load()
    {
        if (!File.Exists(_filePath)) return new List<T>();
        var json = File.ReadAllText(_filePath);
        if (string.IsNullOrWhiteSpace(json)) return new List<T>();
        return JsonSerializer.Deserialize<List<T>>(json, JsonOptions) ?? new List<T>();
    }

    private void Save()
    {
        var tmp = _filePath + ".tmp";
        File.WriteAllText(tmp, JsonSerializer.Serialize(_items, JsonOptions));
        File.Move(tmp, _filePath, overwrite: true);
    }

    public Task<IReadOnlyList<T>> GetAllAsync()
    {
        lock (_lock) return Task.FromResult<IReadOnlyList<T>>(_items.ToList());
    }

    public Task<T?> GetByIdAsync(int id)
    {
        lock (_lock) return Task.FromResult(_items.FirstOrDefault(i => i.Id == id));
    }

    public Task<T> AddAsync(T entity)
    {
        lock (_lock)
        {
            entity.Id = _items.Count == 0 ? 1 : _items.Max(i => i.Id) + 1;
            _items.Add(entity);
            Save();
            return Task.FromResult(entity);
        }
    }

    public Task<bool> UpdateAsync(T entity)
    {
        lock (_lock)
        {
            var idx = _items.FindIndex(i => i.Id == entity.Id);
            if (idx < 0) return Task.FromResult(false);
            _items[idx] = entity;
            Save();
            return Task.FromResult(true);
        }
    }

    public Task<bool> DeleteAsync(int id)
    {
        lock (_lock)
        {
            var removed = _items.RemoveAll(i => i.Id == id);
            if (removed > 0) Save();
            return Task.FromResult(removed > 0);
        }
    }
}
