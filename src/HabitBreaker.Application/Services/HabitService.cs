using HabitBreaker.Application.Interfaces;
using HabitBreaker.Infrastructure.Interfaces;
using HabitBreaker.Domain.Models;
using HabitBreaker.Application.DTO;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace HabitBreaker.Application.Services;

public class HabitService : IHabitService
{
    private readonly IHabitRepository _repository;
    private readonly ILogger<HabitService> _logger;

    public HabitService(IHabitRepository repository, ILogger<HabitService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<string?> CreateHabitAsync(HabitCreateDto createDto, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(createDto.Name))
        {
            throw new FormatException("Habit Name cannot be empty");
        }

        var dbModel = new HabitModel
        {
            Name = createDto.Name
        };

        try
        {
            await _repository.AddAsync(dbModel, cancellationToken);
        }
        catch (DbUpdateException ex)
        {
            _logger.LogInformation("EXCEPTION IN CreateHabitAsync: {Exception}", ex.ToString());
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogInformation("EXCEPTION IN CreateHabitAsync: {Exception}", ex.ToString());
            return null;
        }

        return dbModel.Id;
    }

    public async Task<List<HabitViewDto>> GetHabitsAsync(CancellationToken cancellationToken = default)
    {
        List<HabitModel> dbHabits = await _repository.GetAllAsync();

        return dbHabits.Select(h => new HabitViewDto
        {
            Id = h.Id,
            Name = h.Name
        }).ToList();
    }
}
