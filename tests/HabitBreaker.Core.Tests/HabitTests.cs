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
        string? habitId = null;

        try
        {
            habitId = _habitService.CreateHabit(createDto);
        }
        catch (Exception) { }
        List<HabitViewDto> habits = _habitService.GetAllHabits();

        Assert.NotNull(habitId);
        Assert.Single(habits);
        Assert.Equal("habit1", habits[0].Name);
    }

    [Fact]
    public void WhenHabitCreatedWithEmptyName_HabitCreationRejected()
    {
        HabitCreateDto createDto = new();
        string? habitId = null;

        try
        {
            habitId = _habitService.CreateHabit(createDto);
        }
        catch (Exception) { }
        List<HabitViewDto> habits = _habitService.GetAllHabits();

        Assert.Null(habitId);
        Assert.Empty(habits);
    }

    [Fact]
    public void WhenMultipleHabitsCreated_EachHaveUniqueIdentifiers()
    {
        HabitCreateDto createDto1 = new() { Name = "habit1" };
        HabitCreateDto createDto2 = new() { Name = "habit2" };
        string? habit1Id = null;
        string? habit2Id = null;

        try
        {
            habit1Id = _habitService.CreateHabit(createDto1);
            habit2Id = _habitService.CreateHabit(createDto1);
        }
        catch (Exception) { }
        List<HabitViewDto> habits = _habitService.GetAllHabits();

        Assert.NotEmpty(habits);
        Assert.NotEqual(habits[0].Id, habits[1].Id);
    }
}
