namespace HabitBreaker.Application.Interfaces;

public interface IRepository<T>
{
    Task AddAsync(T entity, CancellationToken cancellationToken = default);
    Task<T?> GetByIdAsync(string id, CancellationToken cancellationToken = default);
    Task<List<T>> GetAllAsync(CancellationToken cancellationToken = default);
    Task SaveAsync(T entity, CancellationToken cancellationToken = default);
}
