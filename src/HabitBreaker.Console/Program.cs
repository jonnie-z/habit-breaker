using HabitBreaker.Application.DTO;
using HabitBreaker.Application.Interfaces;
using HabitBreaker.Application.Services;
using HabitBreaker.Infrastructure.Repositories;

string ConnectionString = "Data Source=../../../habit_breaker.db";

// BUILD SERVICES
IHabitService habitService = new HabitService(
    new SqliteHabitRepository(ConnectionString));

HabitCreateDto createDto = new() { Name = "rawr" };
habitService.CreateHabit(createDto);

List<HabitViewDto> habits = habitService.GetAllHabits();

foreach (var habit in habits)
{
    Console.WriteLine(habit);
}
