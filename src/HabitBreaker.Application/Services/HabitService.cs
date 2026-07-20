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
            Name = h.Name
        }).ToList();
    }
}
