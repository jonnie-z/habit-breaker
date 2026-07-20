using HabitBreaker.Application.DTO;
using HabitBreaker.Domain.Models;

namespace HabitBreaker.Application.Interfaces;

public interface IHabitService
{
    string? CreateHabit(HabitCreateDto createDto);
    List<HabitViewDto> GetAllHabits();
}
