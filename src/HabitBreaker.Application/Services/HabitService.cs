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

    public async Task<Result<HabitId>> CreateHabitAsync(string name, CancellationToken cancellationToken = default)
    {
        var createDto = MapToHabitCreateDto(name);

        if (string.IsNullOrEmpty(createDto.Name))
        {
            return Result<HabitId>.Failure(HabitErrors.EmptyName);
        }

        var habit = MapToHabit(createDto);

        //TODO: try catch?
        await _repository.AddAsync(habit, cancellationToken);

        return Result<HabitId>.Success(habit.Id);
    }

    private static HabitCreateDto MapToHabitCreateDto(string name)
    {
        return new HabitCreateDto() { Name = name ?? string.Empty } ;
    }

    public async Task<Result<HabitViewDto>> GetHabitByIdAsync(HabitId habitId, CancellationToken cancellationToken = default)
    {
        Habit? habit = await _repository.GetByIdAsync(habitId, cancellationToken);

        if (habit is null)
        {
            return Result<HabitViewDto>.Failure(HabitErrors.NotFound);
        }

        return Result<HabitViewDto>.Success(MapToHabitViewDto(habit));
    }

    public async Task<Result<HabitViewDto>> GetHabitByNameAsync(string habitName, CancellationToken cancellationToken = default)
    {
        Habit? habit = await _repository.GetByNameAsync(habitName, cancellationToken);

        if (habit is null)
        {
            return Result<HabitViewDto>.Failure(HabitErrors.NotFound);
        }

        return Result<HabitViewDto>.Success(MapToHabitViewDto(habit));
    }

    public async Task<Result<List<HabitViewDto>>> GetHabitsAsync(CancellationToken cancellationToken = default)
    {
        List<Habit> dbHabits;

        try
        {
            dbHabits = await _repository.GetAllAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            return Result<List<HabitViewDto>>.Failure(new("GetHabits.Unknown", ex.Message));
        }

        List<HabitViewDto> habitViewDtos = dbHabits.Select(h => MapToHabitViewDto(h)).ToList();

        return Result<List<HabitViewDto>>.Success(habitViewDtos);
    }

    public async Task<Result<HabitOccurrenceId>> RecordOccurrenceAsync(HabitId habitId, CancellationToken cancellationToken = default)
    {
        HabitOccurrenceId habitOccurrenceId;

        try
        {
            habitOccurrenceId = await _repository.RecordOccurrenceAsync(habitId, _timeProvider.GetLocalNow(), cancellationToken);
        }
        catch (HabitNotFoundException)
        {
            return Result<HabitOccurrenceId>.Failure(HabitErrors.NotFound);
        }
        catch (Exception ex)
        {
            return Result<HabitOccurrenceId>.Failure(new("RecordOccurrence.Unknown", ex.Message));
        }

        return Result<HabitOccurrenceId>.Success(habitOccurrenceId);
    }

    public async Task<Result<List<HabitOccurrenceViewDto>>> GetHabitOccurrencesByHabitAsync(HabitId habitId, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<HabitOccurrence> habitOccurrences;

        try
        {
            habitOccurrences = await _repository.GetOccurrencesAsync(habitId, cancellationToken);
        }
        catch (Exception ex)
        {
            return Result<List<HabitOccurrenceViewDto>>.Failure(new("GetOccurrences.Unknown", ex.Message));
        }

        List<HabitOccurrenceViewDto> habitOccurrenceViewDtos = habitOccurrences.Select(o => MapToHabitOccurrenceViewDto(o)).ToList();

        return Result<List<HabitOccurrenceViewDto>>.Success(habitOccurrenceViewDtos);
    }

    private static Habit MapToHabit(HabitCreateDto createDto)
    {
        return new Habit(createDto.Name);
    }

    private static HabitViewDto MapToHabitViewDto(Habit habit)
    {
        return new HabitViewDto(habit.Id, habit.Name);
    }

    private static HabitOccurrenceViewDto MapToHabitOccurrenceViewDto(HabitOccurrence habitOccurrence)
    {
        return new HabitOccurrenceViewDto(habitOccurrence.Id, habitOccurrence.Timestamp.ToString());
    }
}
