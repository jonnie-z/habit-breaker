using HabitBreaker.Application.Abstractions;
using HabitBreaker.Application.DTO;
using HabitBreaker.Application.Interfaces;
using HabitBreaker.ConsoleApp.Input;
using HabitBreaker.ConsoleApp.Menus;
using HabitBreaker.ConsoleApp.Output;
using HabitBreaker.Domain.Models;
using HabitBreaker.Domain.Settings;

namespace HabitBreaker.ConsoleApp;

public sealed class ConsoleApplication
{
    private readonly MainMenu _mainMenu;
    private readonly IHabitService _habitService;
    private readonly HabitSettings _settings;

    public ConsoleApplication(MainMenu mainMenu, IHabitService habitService, HabitSettings settings)
    {
        _mainMenu = mainMenu;
        _habitService = habitService;
        _settings = settings;
    }

    public async Task RunAsync(CancellationToken cancellationToken = default)
    {
        Console.WriteLine("======HABITBREAKER======");
        bool exitRequested = false;

        while (!exitRequested)
        {
            var menuResult = await _mainMenu.ShowAsync(cancellationToken);

            if (menuResult == MenuResult.Exit)
            {
                exitRequested = true;
            }
        }
    }

    private async Task RecordOccurrenceAsync(CancellationToken cancellationToken)
    {
        Console.WriteLine("Enter habit name (enter blank name to cancel).");
        Console.Write("Habit name: ");
        string? name = Console.ReadLine();

        if (string.IsNullOrEmpty(name))
        {
            return;
        }

        Result<HabitViewDto> habitResult = await _habitService.GetHabitByNameAsync(name, cancellationToken);

        if (!habitResult.IsSuccess)
        {
            Console.WriteLine("Habit by that name not found. Please try again.");
            return;
        }

        HabitId habitId = habitResult.Value!.Id!;

        var recordResult = await _habitService.RecordOccurrenceAsync(habitId, cancellationToken);

        if (recordResult.IsSuccess)
        {
            Console.WriteLine("Occurrence successfully recorded.");
        }
        else
        {
            Console.WriteLine($"Error occurred recording occurrence: {recordResult.Error!.Description}");
        }
    }

    private async Task ListOccurrencesAsync(CancellationToken cancellationToken)
    {
        Console.WriteLine("Enter habit name (enter blank name to cancel).");
        Console.Write("Habit name: ");
        string? name = Console.ReadLine();

        if (string.IsNullOrEmpty(name))
        {
            return;
        }

        Result<HabitViewDto> habitResult = await _habitService.GetHabitByNameAsync(name, cancellationToken);

        if (!habitResult.IsSuccess)
        {
            Console.WriteLine("Habit by that name not found. Please try again.");
            return;
        }

        HabitViewDto habit = habitResult.Value!;

        Result<List<HabitOccurrenceViewDto>> habitOccurrenceResult = await _habitService.GetHabitOccurrencesByHabitAsync(habit.Id, cancellationToken);

        if (!habitOccurrenceResult.IsSuccess)
        {
            Console.WriteLine("Error occurred finding occurrences.");
            return;
        }

        var habitOccurrences = habitOccurrenceResult.Value!;

        if (habitOccurrences.Count == 0)
        {
            Console.WriteLine("No occurrences found for habit. Good job!");
            return;
        }

        Console.WriteLine($"Occurrences for Habit '{habit.Name}':");

        int count = 1;
        foreach (var habitOccurrence in habitOccurrences)
        {
            Console.WriteLine($"{count}: {habitOccurrence}");
            count++;
        }
    }
}
