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
    Task<string?> CreateHabitAsync(HabitCreateDto createDto, CancellationToken cancellationToken = default);

    Task<List<HabitViewDto>> GetHabitsAsync(CancellationToken cancellationToken = default);
}
