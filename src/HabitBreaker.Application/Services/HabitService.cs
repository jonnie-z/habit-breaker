using HabitBreaker.Application.DTO;
using HabitBreaker.Application.Interfaces;
using HabitBreaker.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace HabitBreaker.Application.Services;

public class HabitService : IHabitService
{
    private readonly IHabitRepository _repository;
    private readonly ILogger<HabitService> _logger;
    private readonly TimeProvider _timeProvider;

    public HabitService(IHabitRepository repository, ILogger<HabitService> logger, TimeProvider timeProvider)
    {
        _repository = repository;
        _logger = logger;
        _timeProvider = timeProvider;
    }

    public async Task<HabitId> CreateHabitAsync(HabitCreateDto createDto, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(createDto.Name))
        {
            throw new FormatException("Habit Name cannot be empty");
        }

        var habit = new Habit(createDto.Name);

        await _repository.AddAsync(habit, cancellationToken);

        return habit.Id;
    }

    public async Task<HabitViewDto> GetHabitByIdAsync(HabitId habitId, CancellationToken cancellationToken = default)
    {
        Habit dbHabit = await _repository.GetByIdAsync(habitId, cancellationToken);

        return new HabitViewDto(dbHabit.Id.ToString(), dbHabit.Name);
    }

    public async Task<List<HabitOccurrenceViewDto>> GetHabitOccurrencesByHabitAsync(HabitId habitId, CancellationToken cancellationToken = default)
    {
        Habit dbHabit = await _repository.GetByIdAsync(habitId, cancellationToken);

        return dbHabit.Occurrences.Select(h => new HabitOccurrenceViewDto(h.Timestamp.ToString())).ToList();
    }

    public async Task<List<HabitViewDto>> GetHabitsAsync(CancellationToken cancellationToken = default)
    {
        List<Habit> dbHabits = await _repository.GetAllAsync();

        return dbHabits.Select(h => new HabitViewDto(h.Id.ToString(), h.Name)).ToList();
    }

    public async Task RecordOccurrenceAsync(HabitId habitId, CancellationToken cancellationToken = default)
    {
        await _repository.RecordOccurrenceAsync(habitId, _timeProvider.GetLocalNow(), cancellationToken);
    }

}
