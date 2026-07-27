using HabitBreaker.Application.Abstractions;
using HabitBreaker.Application.DTO;
using HabitBreaker.Application.Interfaces;
using HabitBreaker.ConsoleApp.Input;
using HabitBreaker.ConsoleApp.Menus;
using HabitBreaker.ConsoleApp.Output;
using HabitBreaker.Domain.Models;

namespace HabitBreaker.ConsoleApp.Commands;

public sealed class RecordOccurrenceCommand : IConsoleCommand
{
    private readonly IHabitService _habitService;
    private readonly IConsoleInput _input;
    private readonly IConsoleOutput _output;

    public string Name => "Record habit occurrence";

    public RecordOccurrenceCommand(IHabitService habitService, IConsoleInput input, IConsoleOutput output)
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

        HabitId habitId = habitResult.Value!.Id!;

        var recordResult = await _habitService.RecordOccurrenceAsync(habitId, cancellationToken);

        if (recordResult.IsSuccess)
        {
            _output.WriteLine("Occurrence successfully recorded.");
        }
        else
        {
            _output.WriteLine($"Error occurred recording occurrence: {recordResult.Error!.Description}");
        }

        return MenuAction.Continue;
    }
}
