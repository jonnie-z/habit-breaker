using HabitBreaker.Application.Interfaces;
using HabitBreaker.ConsoleApp.Commands;
using HabitBreaker.ConsoleApp.Input;
using HabitBreaker.ConsoleApp.Output;

namespace HabitBreaker.ConsoleApp.Menus;

public class MenuCommands
{
    private readonly IHabitService _habitService;
    private readonly IConsoleInput _input;
    private readonly IConsoleOutput _output;

    public MenuCommands(IHabitService habitService, IConsoleInput input, IConsoleOutput output)
    {
        _habitService = habitService;
        _input = input;
        _output = output;
    }

    public List<IConsoleCommand> MainMenuCommands() =>
    [
        new CreateHabitCommand(_habitService, _input, _output),
        new ListHabitsCommand(_habitService, _input, _output),
        new RecordOccurrenceCommand(_habitService, _input, _output),
        new ListOccurrencesCommand(_habitService, _input, _output),
        new ExitCommand()
    ]; 

}
