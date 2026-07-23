using HabitBreaker.Application.Abstractions;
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

    public async Task<Result<HabitId>> CreateHabitAsync(HabitCreateDto createDto, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(createDto.Name))
        {
            return Result<HabitId>.Failure(HabitErrors.EmptyName);
        }

        var habit = MapToHabit(createDto);

        //TODO: try catch?
        await _repository.AddAsync(habit, cancellationToken);

        return Result<HabitId>.Success(habit.Id);
    }

    private Habit MapToHabit(HabitCreateDto createDto)
    {
        return new Habit(createDto.Name);
    }

    public async Task<Result<HabitViewDto>> GetHabitByIdAsync(HabitId habitId, CancellationToken cancellationToken = default)
    {
        Habit? habit = await _repository.GetByIdAsync(habitId, cancellationToken);

        if (habit is null)
        {
            return Result<HabitViewDto>.Failure(HabitErrors.NotFound);
        }

        return Result<HabitViewDto>.Success(MapToViewDto(habit));
    }

    private HabitViewDto MapToViewDto(Habit habit)
    {
        return new HabitViewDto(habit.Id.ToString(), habit.Name);
    }

    public async Task<Result<List<HabitOccurrenceViewDto>>> GetHabitOccurrencesByHabitAsync(HabitId habitId, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<HabitOccurrence> habitOccurrences = await _repository.GetOccurrencesAsync(habitId, cancellationToken);

        return habitOccurrences.Select(o => new HabitOccurrenceViewDto(o.Timestamp.ToString())).ToList();
    }

    public async Task<Result<List<HabitViewDto>>> GetHabitsAsync(CancellationToken cancellationToken = default)
    {
        List<Habit> dbHabits = await _repository.GetAllAsync(cancellationToken);

        return dbHabits.Select(h => new HabitViewDto(h.Id.ToString(), h.Name)).ToList();
    }

    public Task<Result<HabitOccurrenceId>> RecordOccurrenceAsync(HabitId habitId, CancellationToken cancellationToken = default)
    {
        return _repository.RecordOccurrenceAsync(habitId, _timeProvider.GetLocalNow(), cancellationToken);
    }

}
