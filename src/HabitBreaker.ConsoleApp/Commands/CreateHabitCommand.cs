using HabitBreaker.Application.Abstractions;
using HabitBreaker.Application.DTO;
using HabitBreaker.Application.Interfaces;
using HabitBreaker.Application.Services;
using HabitBreaker.ConsoleApp.Input;
using HabitBreaker.ConsoleApp.Menus;
using HabitBreaker.ConsoleApp.Output;
using HabitBreaker.Domain.Models;

namespace HabitBreaker.ConsoleApp.Commands;

public sealed class CreateHabitCommand : IConsoleCommand
{
    private readonly IHabitService _habitService;
    private readonly IConsoleInput _input;
    private readonly IConsoleOutput _output;

    public string Name => "Create a habit";

    public CreateHabitCommand(IHabitService habitService, IConsoleInput input, IConsoleOutput output)
    {
        _habitService = habitService;
        _input = input;
        _output = output;
    }

    public async Task<MenuAction> ExecuteAsync(
        CancellationToken cancellationToken = default)
    {
        _output.Write("Habit name: ");

        string? name = _input.ReadLine();

        if (string.IsNullOrWhiteSpace(name))
        {
            _output.WriteLine("A habit name is required.");
            return MenuAction.Continue;
        }

        Result<HabitId> result = await _habitService.CreateHabitAsync(name, cancellationToken);

        if (!result.IsSuccess)
        {
            _output.WriteLine(result.Error!.Description);
            return MenuAction.Continue;
        }

        _output.WriteLine("Habit created.");
        return MenuAction.Continue;
    }
}
