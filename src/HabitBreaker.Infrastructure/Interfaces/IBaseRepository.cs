namespace HabitBreaker.Infrastructure.Interfaces;

public interface IBaseRepository<T>
{
    Task AddAsync(T entity, CancellationToken cancellationToken = default);
    Task<T?> GetByIdAsync(string id);
    Task<List<T>> GetAllAsync();
}
