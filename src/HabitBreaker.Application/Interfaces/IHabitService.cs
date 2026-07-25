using HabitBreaker.Application.Abstractions;
using HabitBreaker.Application.DTO;
using HabitBreaker.Domain.Models;

namespace HabitBreaker.Application.Interfaces;

public interface IHabitService
{
    /// <summary>
    /// Creates a habit in the repository. If Habit Name is missing, throws FormatException.
    /// </summary>
    /// <param name="createDto"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    /// <exception cref="FormatException">Thrown when the Habit Name is missing.</exception>
    Task<Result<HabitId>> CreateHabitAsync(string name, CancellationToken cancellationToken = default);

    Task<Result<List<HabitViewDto>>> GetHabitsAsync(CancellationToken cancellationToken = default);

    Task<Result<HabitViewDto>> GetHabitByIdAsync(HabitId habitId, CancellationToken cancellationToken = default);

    Task<Result<HabitViewDto>> GetHabitByNameAsync(string name, CancellationToken cancellationToken = default);

    Task<Result<List<HabitOccurrenceViewDto>>> GetHabitOccurrencesByHabitAsync(HabitId habitId, CancellationToken cancellationToken = default);

    Task<Result<HabitOccurrenceId>> RecordOccurrenceAsync(HabitId habitId, CancellationToken cancellationToken = default);
}
