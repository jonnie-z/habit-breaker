using HabitBreaker.Application.Abstractions;
using HabitBreaker.Application.DTO;
using HabitBreaker.Application.Interfaces;
using HabitBreaker.Application.Services;
using HabitBreaker.Domain.Models;
using HabitBreaker.Infrastructure.Persistence;
using HabitBreaker.Infrastructure.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using System.Diagnostics;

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
        var timeProvider = TimeProvider.System;
        _habitService = new HabitService(repository, logger, timeProvider);
    }

    // ** [HB-001] ** //
    [Fact]
    public async Task WhenValidHabitCreated_HabitAppearsInList()
    {
        HabitCreateDto createDto = new() { Name = "habit1" };

        Result<HabitId> habitIdResult = await _habitService.CreateHabitAsync(createDto);
        Assert.True(habitIdResult.IsSuccess);

        Result<List<HabitViewDto>> habitsResult = await _habitService.GetHabitsAsync();
        Assert.True(habitsResult.IsSuccess);

        List<HabitViewDto> habits = habitsResult.Value!;

        Assert.Single(habits);
        Assert.Equal("habit1", habits[0].Name);
    }

    [Fact]
    public async Task WhenHabitCreatedWithEmptyName_HabitCreationRejected()
    {
        HabitCreateDto createDto = new();
        HabitId? habitId = null;

        Result<HabitId> habitIdResult = await _habitService.CreateHabitAsync(createDto);
        Assert.False(habitIdResult.IsSuccess);

        Result<List<HabitViewDto>> habitsResult = await _habitService.GetHabitsAsync();
        Assert.True(habitsResult.IsSuccess);

        List<HabitViewDto> habits = habitsResult.Value!;

        Assert.Null(habitId);
        Assert.Empty(habits);
    }

    [Fact]
    public async Task WhenMultipleHabitsCreated_EachHaveUniqueIdentifiers()
    {
        HabitCreateDto createDto1 = new() { Name = "habit1" };
        HabitCreateDto createDto2 = new() { Name = "habit2" };

        Result<HabitId> habitIdResult1 = await _habitService.CreateHabitAsync(createDto1);
        Result<HabitId> habitIdResult2 = await _habitService.CreateHabitAsync(createDto2);
        Assert.True(habitIdResult1.IsSuccess);
        Assert.True(habitIdResult2.IsSuccess);

        Result<List<HabitViewDto>> habitsResult = await _habitService.GetHabitsAsync();
        Assert.True(habitsResult.IsSuccess);

        List<HabitViewDto> habits = habitsResult.Value!;

        Assert.NotEmpty(habits);
        Assert.NotEqual(habits[0].Id, habits[1].Id);
    }

    [Fact]
    public async Task Console_UserCanCreateHabit()
    {
        var process = new Process
        {
            StartInfo = new ProcessStartInfo
            {
                FileName = "HabitBreaker.ConsoleApp.exe",
                RedirectStandardInput = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false
            }
        };

        process.Start();

        await process.StandardInput.WriteLineAsync("1");
        await process.StandardInput.WriteLineAsync("Exercise");
        await process.StandardInput.WriteLineAsync("0");
        process.StandardInput.Close();

        string output = await process.StandardOutput.ReadToEndAsync();

        await process.WaitForExitAsync();

        Assert.Contains("Habit created.", output);
    }

    [Fact]
    public async Task Console_UserCanListHabits()
    {
        var process = new Process
        {
            StartInfo = new ProcessStartInfo
            {
                FileName = "HabitBreaker.ConsoleApp.exe",
                RedirectStandardInput = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false
            }
        };

        process.Start();

        await process.StandardInput.WriteLineAsync("1");
        await process.StandardInput.WriteLineAsync("Exercise");
        await process.StandardInput.WriteLineAsync("2");
        await process.StandardInput.WriteLineAsync("0");
        process.StandardInput.Close();

        string output = await process.StandardOutput.ReadToEndAsync();

        await process.WaitForExitAsync();

        Assert.Contains(": Exercise", output);
    }

    //Given multiple occurrences for a habit, when I view its history, then all occurrences are displayed in chronological order with their timestamps.
    //Given a persisted occurrence, when I close and reopen the application, then the occurrence remains in that habit's history.
    //Given a nonexistent habit identifier, when I try to log or retrieve occurrences, then the operation is rejected with a useful message and no occurrence is saved.
    //Given two habits, when I view one habit's history, then occurrences belonging to the other habit are not included.

    // ** [HB-002] ** //
    [Fact]
    public async Task GivenExistingHabit_WhenOccurrenceLogged_ItPersists()
    {
        HabitCreateDto habit = new() { Name = "Exercise" };
        Result<HabitId> habitResult = await _habitService.CreateHabitAsync(habit);
        Assert.True(habitResult.IsSuccess);

        HabitId habitId = habitResult.Value!;

        DateTimeOffset offset = DateTimeOffset.Now;
        string timestamp = offset.ToString();

        await _habitService.RecordOccurrenceAsync(habitId);

        Result<List<HabitOccurrenceViewDto>> occurrencesResult = await _habitService.GetHabitOccurrencesByHabitAsync(habitId);
        Assert.True(occurrencesResult.IsSuccess);

        List<HabitOccurrenceViewDto> occurrences = occurrencesResult.Value!;

        Assert.Single(occurrences);
        Assert.Equal(timestamp, occurrences[0].Timestamp);
    }

    [Fact]
    public async Task GivenOccurrence_WhenAppReopens_OccurrenceInHistory()
    {
        //E2E
    }

    [Fact]
    public async Task GivenNonexistentHabitId_WhenLogOccurrence_RejectedWithMessage()
    {
        DateTimeOffset offset = DateTimeOffset.Now;

    }



    public void Dispose()
    {
        _connection.Dispose();
    }
}
