using HabitBreaker.Domain.Models;

namespace HabitBreaker.Application.Interfaces;

public interface IHabitRepository
{
    Task AddAsync(Habit habit, CancellationToken cancellationToken = default);
    Task<Habit> GetByIdAsync(HabitId habitId, CancellationToken cancellationToken = default);
    Task<List<Habit>> GetAllAsync(CancellationToken cancellationToken = default);
    //Task SaveAsync(Habit habit, CancellationToken cancellationToken = default);
    Task RecordOccurrenceAsync(HabitId habit, DateTimeOffset timestamp, CancellationToken cancellationToken = default);
}
