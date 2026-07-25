using HabitBreaker.Application.Interfaces;
using HabitBreaker.Application.Services;
using HabitBreaker.ConsoleApp.Menus;
using HabitBreaker.ConsoleApp.Output;

namespace HabitBreaker.ConsoleApp.Commands;

public sealed class ListHabitsCommand : IConsoleCommand
{
    private readonly IHabitService _habitService;
    private readonly IConsoleOutput _output;

    public string Name => "List habits";

    public ListHabitsCommand(IHabitService habitService, IConsoleOutput output)
    {
        _habitService = habitService;
        _output = output;
    }

    public async Task<MenuAction> ExecuteAsync(CancellationToken cancellationToken = default)
    {
        _output.WriteLine();
        _output.WriteLine("----CURRENT HABITS----");

        var habitsResult = await _habitService.GetHabitsAsync(cancellationToken);

        if (!habitsResult.IsSuccess)
        {
            _output.WriteLine($"No habits found.");
            return MenuAction.Continue;
        }

        var habits = habitsResult.Value!;

        int count = 1;
        foreach (var habit in habits)
        {
            _output.WriteLine($"{count}: {habit}");
            count++;
        }

        return MenuAction.Continue;
    }
}
