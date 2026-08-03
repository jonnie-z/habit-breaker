using HabitBreaker.Application.Abstractions;
using HabitBreaker.Application.DTO;
using HabitBreaker.Application.Interfaces;
using HabitBreaker.Application.Services;
using HabitBreaker.ConsoleApp.Commands;
using HabitBreaker.Domain.Models;
using HabitBreaker.Infrastructure.Persistence;
using HabitBreaker.Infrastructure.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.VisualStudio.TestPlatform.CommunicationUtilities;
using Newtonsoft.Json.Linq;
using System.Globalization;
using System.Numerics;
using System.Timers;

namespace HabitBreaker.Core.Tests;

public class HabitTests : IDisposable
{
    private readonly AppDbContext _context;
    private readonly SqliteConnection _connection;
    private readonly IHabitService _habitService;

    public HabitTests()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .Options;

        _context = new AppDbContext(options);
        _context.Database.EnsureCreated();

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
        Result<HabitId> habitIdResult = await _habitService.CreateHabitAsync("habit1");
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
        HabitId? habitId = null;

        Result<HabitId> habitIdResult = await _habitService.CreateHabitAsync(string.Empty);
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
        Result<HabitId> habitIdResult1 = await _habitService.CreateHabitAsync("habit1");
        Result<HabitId> habitIdResult2 = await _habitService.CreateHabitAsync("habit2");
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
        using var database = new TemporaryConsoleDatabase();

        ConsoleRunResult runResult = await RunConsoleAsync(
            database.ConnectionString,
            "1",
            "Exercise",
            "5");

        Assert.True(runResult.ExitCode == 0, runResult.Error);
        Assert.Contains("Habit created.", runResult.Output);
    }

    [Fact]
    public async Task Console_UserCanListHabits()
    {
        using var database = new TemporaryConsoleDatabase();

        ConsoleRunResult runResult = await RunConsoleAsync(
            database.ConnectionString,
            "1",
            "Exercise",
            "2",
            "",
            "5");

        Assert.True(runResult.ExitCode == 0, runResult.Error);
        Assert.Contains(": Exercise", runResult.Output);
    }

    // ** [HB-002] ** //
    [Fact]
    public async Task GivenExistingHabit_WhenOccurrenceLogged_ItPersists()
    {
        Result<HabitId> habitResult = await _habitService.CreateHabitAsync("Exercise");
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
    public async Task Console_GivenOccurrences_CanBeListedForHabit()
    {
        using var database = new TemporaryConsoleDatabase();

        ConsoleRunResult runResult = await RunConsoleAsync(
            database.ConnectionString,
            "1",
            "Exercise",
            "3",
            "Exercise",
            "4",
            "Exercise",
            "5");

        Assert.True(runResult.ExitCode == 0, runResult.Error);

        Assert.Contains("'Exercise':", runResult.Output);
        Assert.Contains("1:", runResult.Output);
    }

    [Fact]
    public async Task Console_GivenOccurrence_WhenAppReopens_OccurrenceInHistory()
    {
        using var database = new TemporaryConsoleDatabase();

        ConsoleRunResult createResult = await RunConsoleAsync(
            database.ConnectionString,
            "1",
            "Exercise",
            "3",
            "Exercise",
            "5");

        Assert.True(createResult.ExitCode == 0, createResult.Error);

        ConsoleRunResult listResult = await RunConsoleAsync(
            database.ConnectionString,
            "4",
            "Exercise",
            "5");

        Assert.True(listResult.ExitCode == 0, createResult.Error);
        Assert.Contains("'Exercise':", listResult.Output);
        Assert.Contains("1:", listResult.Output);
    }

    [Fact]
    public async Task GivenNonexistentHabitId_WhenLogOccurrence_RejectedWithMessage()
    {
        DateTimeOffset offset = DateTimeOffset.Now;

        Result<HabitOccurrenceId> habitOccurrenceResult = await _habitService.RecordOccurrenceAsync(new(new()));

        Assert.False(habitOccurrenceResult.IsSuccess);
        Assert.NotNull(habitOccurrenceResult.Error);
        Assert.NotNull(habitOccurrenceResult.Error.Description);
    }

    [Fact]
    public async Task WhenListHabitsCommandInvoked_DisplaysEmptyMessage()
    {
        var console = new FakeConsole();

        var command = new ListHabitsCommand(_habitService, console, console);

        await command.ExecuteAsync();

        Assert.Contains("No habits have been created.", console.ToString());
    }

    [Fact]
    public async Task GivenTwoHabits_WhenViewHabitHistory_OnlyOwnedOccurrencesShow()
    {
        var setupConsole = new FakeConsole("Smoking", "Drinking", "Smoking", "Drinking");
        var resultConsole = new FakeConsole("Smoking");

        List<IConsoleCommand> commands =
            [
                new CreateHabitCommand(_habitService, setupConsole, setupConsole),
                new CreateHabitCommand(_habitService, setupConsole, setupConsole),
                new RecordOccurrenceCommand(_habitService, setupConsole, setupConsole),
                new RecordOccurrenceCommand(_habitService, setupConsole, setupConsole),
                new ListOccurrencesCommand(_habitService, resultConsole, resultConsole)
            ];

        foreach (var command in commands)
        {
            await command.ExecuteAsync();
        }

        Assert.Contains("1:", resultConsole.ToString());
        Assert.DoesNotContain("2: ", resultConsole.ToString());
    }

    // ** [HB-003] ** //

    //Given occurrences separated by clean days, when I view progress, then the current chain, maximum chain, and number of broken chains match the history.
    //Given multiple occurrences on one calendar day, when progress is calculated, then they increase the occurrence total individually but represent only one occurrence-day and one possible chain break.
    //Given an occurrence today, when I view progress, then the current chain is zero even though today is not yet complete.
    //Given no occurrence today, when I view progress, then the current chain includes consecutive clean completed days through yesterday but does not count the unfinished current day.
    //Given at least one occurrence, when I view progress, then I see the exact elapsed time since the most recent occurrence.
    //Given a nonexistent habit identifier, when I request progress, then the operation is rejected with a useful message.

    [Fact]
    public async Task GivenNoOccurrences_WhenViewProgress_SummaryShowNoBrokenChains()
    {
        //    Given a habit with no occurrences, when I view its progress, then the current and maximum chains reflect the completed clean days since tracking began and broken chains is zero.
        // create habit, do not create occurrences
        var console = new FakeConsole("Flexercise");

        var createHabitCommand = new CreateHabitCommand(_habitService, console, console);
        await createHabitCommand.ExecuteAsync();
        Result<HabitViewDto> habitViewResult = await _habitService.GetHabitByNameAsync("Flexercise");
        if (!habitViewResult.IsSuccess)
        {
            throw new Exception("Habit should have been created.");
        }

        HabitId habitId = habitViewResult.Value!.Id;

        // generate summary
        var generateSummaryCommand = new GenerateHabitSummaryCommand(habitId, _habitService, console, console);
        await generateSummaryCommand.ExecuteAsync();

        Assert.Contains("Current Chain: 0", console.ToString());
        Assert.Contains("Maximum Chain: 0", console.ToString());
        Assert.Contains("Broken Chains: 0", console.ToString());
    }


    // ** HELPERS **
    private static async Task<ConsoleRunResult> RunConsoleAsync(string connectionString,
        params string[] inputLines)
    {
        await using var application = new ConsoleAppProcess(connectionString);

        application.Start();

        foreach (string line in inputLines)
        {
            await application.Process.StandardInput.WriteLineAsync(line);
        }

        application.Process.StandardInput.Close();

        Task<string> outputTask = application.Process.StandardOutput.ReadToEndAsync();

        Task<string> errorTask = application.Process.StandardError.ReadToEndAsync();

        await application.Process.WaitForExitAsync();

        return new ConsoleRunResult(application.Process.ExitCode, await outputTask, await errorTask);
    }


    public void Dispose()
    {
        _context.Dispose();
        _connection.Close();
        _connection.Dispose();
    }
}
