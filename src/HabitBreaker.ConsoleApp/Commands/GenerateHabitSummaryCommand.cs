using HabitBreaker.Application.Interfaces;
using HabitBreaker.ConsoleApp.Input;
using HabitBreaker.ConsoleApp.Menus;
using HabitBreaker.ConsoleApp.Output;
using HabitBreaker.Domain.Models;

namespace HabitBreaker.ConsoleApp.Commands;

public sealed class GenerateHabitSummaryCommand : IConsoleCommand
{
    private readonly HabitId _habitId;
    private readonly IHabitService _habitService;
    private readonly IConsoleInput _input;
    private readonly IConsoleOutput _output;

    public string Name => "Generate habit summary";

    public GenerateHabitSummaryCommand(HabitId habitId, IHabitService habitService, IConsoleInput input, IConsoleOutput output)
    {
        _habitId = habitId;
        _habitService = habitService;
        _input = input;
        _output = output;
    }

    public async Task<MenuAction> ExecuteAsync(CancellationToken cancellationToken = default)
    {
        // use IHabitService with HabitId to calculate - HabitService can delegate - use strategy if there are different algorithms?

        // current chain
        _output.WriteLine("Current Chain: 0");
        //maximum chain
        _output.WriteLine("Maximum Chain: 0");
        //broken chains
        _output.WriteLine("Broken Chains: 0");

        return MenuAction.Continue;
    }
}
