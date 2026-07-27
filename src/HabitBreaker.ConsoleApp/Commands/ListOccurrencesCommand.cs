using HabitBreaker.Application.Abstractions;
using HabitBreaker.Application.DTO;
using HabitBreaker.Application.Interfaces;
using HabitBreaker.ConsoleApp.Input;
using HabitBreaker.ConsoleApp.Menus;
using HabitBreaker.ConsoleApp.Output;

namespace HabitBreaker.ConsoleApp.Commands;

public sealed class ListOccurrencesCommand : IConsoleCommand
{
    private readonly IHabitService _habitService;
    private readonly IConsoleInput _input;
    private readonly IConsoleOutput _output;

    public string Name => "List habit occurrences";

    public ListOccurrencesCommand(IHabitService habitService, IConsoleInput input, IConsoleOutput output)
    {
        _habitService = habitService;
        _input = input;
        _output = output;
    }

    public async Task<MenuAction> ExecuteAsync(CancellationToken cancellationToken = default)
    {
        _output.WriteLine("Enter habit name (enter blank name to cancel).");
        _output.Write("Habit name: ");
        string? name = _input.ReadLine();

        if (string.IsNullOrEmpty(name))
        {
            return MenuAction.Continue;
        }

        Result<HabitViewDto> habitResult = await _habitService.GetHabitByNameAsync(name, cancellationToken);

        if (!habitResult.IsSuccess)
        {
            _output.WriteLine("Habit by that name not found. Please try again.");
            return MenuAction.Continue;
        }

        HabitViewDto habit = habitResult.Value!;

        Result<List<HabitOccurrenceViewDto>> habitOccurrenceResult = await _habitService.GetHabitOccurrencesByHabitAsync(habit.Id, cancellationToken);

        if (!habitOccurrenceResult.IsSuccess)
        {
            _output.WriteLine("Error occurred finding occurrences.");
            return MenuAction.Continue;
        }

        var habitOccurrences = habitOccurrenceResult.Value!;

        if (habitOccurrences.Count == 0)
        {
            _output.WriteLine("No occurrences found for habit. Good job!");
            return MenuAction.Continue;
        }

        _output.WriteLine($"Occurrences for Habit '{habit.Name}':");

        int count = 1;
        foreach (var habitOccurrence in habitOccurrences)
        {
            _output.WriteLine($"{count}: {habitOccurrence}");
            count++;
        }

        return MenuAction.Continue;
    }
}
