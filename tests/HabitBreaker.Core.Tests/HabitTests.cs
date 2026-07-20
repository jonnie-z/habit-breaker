using HabitBreaker.Application.DTO;
using HabitBreaker.Application.Interfaces;
using HabitBreaker.Application.Services;
using HabitBreaker.Infrastructure;
using HabitBreaker.Infrastructure.Interfaces;
using HabitBreaker.Infrastructure.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace HabitBreaker.Core.Tests;

public class HabitTests
{
    private readonly IHabitService _habitService;
    private readonly SqliteConnection _connection;
    private readonly DbContextOptions<AppDbContext> _contextOptions;

    //Given a saved habit, when I close and reopen the application, then it remains available.
    //Given a blank name, when I try to create a habit, then creation is rejected with a useful message.
    //Given multiple habits, when I list them, then each has a stable identifier suitable for later commands.
    public HabitTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        _contextOptions = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .Options;

        IHabitRepository inMemoryHabitRepository = new SqliteHabitRepository(_contextOptions);
        _habitService = new HabitService(inMemoryHabitRepository);
    }

    [Fact]
    public void WhenValidHabitCreated_HabitAppearsInList()
    {
        HabitCreateDto createDto = new() { Name = "habit1" };

        string? habitId = _habitService.CreateHabit(createDto);
        List<HabitViewDto> habits = _habitService.GetAllHabits();

        Assert.NotNull(habitId);
        Assert.Single(habits);
        Assert.Equal("habit1", habits[0].Name);
    }
}
