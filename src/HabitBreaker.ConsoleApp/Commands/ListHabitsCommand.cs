using HabitBreaker.Application.Interfaces;
using HabitBreaker.Application.Services;
using HabitBreaker.ConsoleApp.Input;
using HabitBreaker.ConsoleApp.Menus;
using HabitBreaker.ConsoleApp.Output;
using HabitBreaker.Domain.Models;

namespace HabitBreaker.ConsoleApp.Commands;

public sealed class ListHabitsCommand : IConsoleCommand
{
    private readonly IHabitService _habitService;
    private readonly IConsoleInput _input;
    private readonly IConsoleOutput _output;

    public string Name => "List habits";

    public ListHabitsCommand(IHabitService habitService, IConsoleInput input, IConsoleOutput output)
    {
        _habitService = habitService;
        _input = input;
        _output = output;
    }

    public async Task<MenuAction> ExecuteAsync(CancellationToken cancellationToken = default)
    {
        _output.WriteLine();
        _output.WriteLine("----CURRENT HABITS----");

        var habitsResult = await _habitService.GetHabitsAsync(cancellationToken);

        if (!habitsResult.IsSuccess)
        {
            _output.WriteLine($"An issue occurred getting Habits.");
            return MenuAction.Continue;
        }

        var habits = habitsResult.Value!;

        if (habits.Count == 0)
        {
            _output.WriteLine("No habits have been created.");
            return MenuAction.Continue;
        }

        int count = 1;
        foreach (var habit in habits)
        {
            _output.WriteLine($"{count}: {habit}");
            count++;
        }

        _output.WriteLine("Do you wish to view a summary of a Habit?");
        _output.WriteLine("If yes, type its name. If no, hit ENTER without entering name.");
        string? userInput = _input.ReadLine();

        if (!string.IsNullOrWhiteSpace(userInput))
        {
            HabitId habitId = habits.Single(x => x.Name == userInput).Id;
            var generateSummaryCommand = new GenerateHabitSummaryCommand(habitId, _habitService, _input, _output);
            return await generateSummaryCommand.ExecuteAsync(cancellationToken);
        }

        return MenuAction.Continue;
    }
}
