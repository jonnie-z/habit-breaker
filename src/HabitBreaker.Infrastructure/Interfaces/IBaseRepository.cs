namespace HabitBreaker.Infrastructure.Interfaces;

public interface IBaseRepository<T>
{
    void Add(T entity);
    T? GetById(Guid id);
    List<T> GetAll();
}
