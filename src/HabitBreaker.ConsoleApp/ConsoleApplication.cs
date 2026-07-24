using HabitBreaker.Application.DTO;
using HabitBreaker.Application.Interfaces;
using HabitBreaker.Domain.Models;
using HabitBreaker.Domain.Settings;

namespace HabitBreaker.ConsoleApp;

public sealed class ConsoleApplication
{
    private readonly IHabitService _habitService;
    private readonly HabitSettings _settings;

    public ConsoleApplication(IHabitService habitService, HabitSettings settings)
    {
        _habitService = habitService;
        _settings = settings;
    }

    public async Task RunAsync(CancellationToken cancellationToken = default)
    {
        bool exitRequested = false;

        while (!exitRequested)
        {
            ShowMenu();

            string? input = Console.ReadLine();

            switch (input)
            {
                case "1":
                    await CreateHabitAsync(cancellationToken);
                    break;

                case "2":
                    await ListHabitsAsync(cancellationToken);
                    break;

                case "0":
                    exitRequested = true;
                    break;

                default:
                    Console.WriteLine("Invalid selection.");
                    break;
            }
        }
    }

    private static void ShowMenu()
    {
        Console.WriteLine();
        Console.WriteLine("HabitBreaker");
        Console.WriteLine("1. Create habit");
        Console.WriteLine("2. List habits");
        Console.WriteLine("0. Exit");
        Console.Write("> ");
    }

    private async Task CreateHabitAsync(CancellationToken cancellationToken)
    {
        Console.Write("Habit name: ");
        string? name = Console.ReadLine();

        HabitCreateDto createDto = new() { Name = name ?? string.Empty };

        try
        {
            await _habitService.CreateHabitAsync(createDto, cancellationToken);
            Console.WriteLine("Habit created.");
        }
        catch (FormatException)
        {
            Console.WriteLine("Habit must have a name.");
        }
    }

    private async Task ListHabitsAsync(CancellationToken cancellationToken)
    {
        var habitsResult = await _habitService.GetHabitsAsync(cancellationToken);

        if (!habitsResult.IsSuccess)
        {
            Console.WriteLine($"No habits found.");
            return;
        }

        var habits = habitsResult.Value!;

        foreach (var habit in habits)
        {
            Console.WriteLine($"{habit.Id}: {habit.Name}");
        }
    }
}
