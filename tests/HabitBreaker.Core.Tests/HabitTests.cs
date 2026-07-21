using HabitBreaker.Application.DTO;
using HabitBreaker.Application.Interfaces;
using HabitBreaker.Application.Services;
using HabitBreaker.Infrastructure.Context;
using HabitBreaker.Infrastructure.Interfaces;
using HabitBreaker.Infrastructure.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.VisualStudio.TestPlatform.CommunicationUtilities;

namespace HabitBreaker.Core.Tests;

public class HabitTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly IHabitService _habitService;

    public HabitTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .Options;

        using var context = new AppDbContext(options);
        context.Database.EnsureCreated();

        var contextFactory = new TestDbContextFactory(options);

        IHabitRepository repository = new SqliteHabitRepository(contextFactory);

        var logger = NullLogger<HabitService>.Instance;
        _habitService = new HabitService(repository, logger);
    }

    // ** [HB-001] ** //
    [Fact]
    public async Task WhenValidHabitCreated_HabitAppearsInList()
    {
        HabitCreateDto createDto = new() { Name = "habit1" };
        string? habitId = null;

        try
        {
            habitId = await _habitService.CreateHabitAsync(createDto);
        }
        catch (Exception) { }
        List<HabitViewDto> habits = await _habitService.GetHabitsAsync();

        Assert.NotNull(habitId);
        Assert.Single(habits);
        Assert.Equal("habit1", habits[0].Name);
    }

    [Fact]
    public async Task WhenHabitCreatedWithEmptyName_HabitCreationRejected()
    {
        HabitCreateDto createDto = new();
        string? habitId = null;

        try
        {
            habitId = await _habitService.CreateHabitAsync(createDto);
        }
        catch (Exception) { }
        List<HabitViewDto> habits = await _habitService.GetHabitsAsync();

        Assert.Null(habitId);
        Assert.Empty(habits);
    }

    [Fact]
    public async Task WhenMultipleHabitsCreated_EachHaveUniqueIdentifiers()
    {
        HabitCreateDto createDto1 = new() { Name = "habit1" };
        HabitCreateDto createDto2 = new() { Name = "habit2" };
        string? habit1Id = null;
        string? habit2Id = null;

        try
        {
            habit1Id = await _habitService.CreateHabitAsync(createDto1);
            habit2Id = await _habitService.CreateHabitAsync(createDto1);
        }
        catch (Exception) { }
        List<HabitViewDto> habits = await _habitService.GetHabitsAsync();

        Assert.NotEmpty(habits);
        Assert.NotEqual(habits[0].Id, habits[1].Id);
    }

    //Given an existing habit, when I log an occurrence, then an occurrence with its own stable identifier, the habit identifier, and a timestamp is persisted.
    //Given multiple occurrences for a habit, when I view its history, then all occurrences are displayed in chronological order with their timestamps.
    //Given a persisted occurrence, when I close and reopen the application, then the occurrence remains in that habit's history.
    //Given a nonexistent habit identifier, when I try to log or retrieve occurrences, then the operation is rejected with a useful message and no occurrence is saved.
    //Given two habits, when I view one habit's history, then occurrences belonging to the other habit are not included.

    // ** [HB-002] ** //
    [Fact]
    public async Task GivenExistingHabit_WhenOccurrenceLogged_ItPersists()
    {

    }


    public void Dispose()
    {
        _connection.Dispose();
    }
}
