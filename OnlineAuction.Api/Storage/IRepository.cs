using OnlineAuction.Api.Models;

namespace OnlineAuction.Api.Storage;

/// <summary>Загальний асинхронний інтерфейс репозиторію (Data Access Layer).</summary>
public interface IRepository<T> where T : class, IEntity
{
    Task<IReadOnlyList<T>> GetAllAsync();
    Task<T?> GetByIdAsync(int id);
    Task<T> AddAsync(T entity);
    Task<bool> UpdateAsync(T entity);
    Task<bool> DeleteAsync(int id);
}
