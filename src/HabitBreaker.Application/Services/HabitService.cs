using HabitBreaker.Application.Interfaces;
using HabitBreaker.Infrastructure.Interfaces;
using HabitBreaker.Domain.Models;
using HabitBreaker.Application.DTO;
using Microsoft.EntityFrameworkCore;

namespace HabitBreaker.Application.Services;

public class HabitService : IHabitService
{
    private readonly IHabitRepository _repository;

    public HabitService(IHabitRepository repository)
    {
        _repository = repository;
    }

    public string? CreateHabit(HabitCreateDto createDto)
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
            _repository.Add(dbModel);
        }
        catch (DbUpdateException ex)
        {
            //TODO: Logger
            return null;
        }
        catch (Exception ex)
        {
            //TODO: Logger
            return null;
        }

        return dbModel.Id;
    }

    public List<HabitViewDto> GetAllHabits()
    {
        List<HabitModel> dbHabits = _repository.GetAll();

        return dbHabits.Select(h => new HabitViewDto
        {
            Id = h.Id,
            Name = h.Name
        }).ToList();
    }
}
