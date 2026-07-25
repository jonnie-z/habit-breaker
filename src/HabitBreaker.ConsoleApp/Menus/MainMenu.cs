using HabitBreaker.ConsoleApp.Commands;
using HabitBreaker.ConsoleApp.Input;
using HabitBreaker.ConsoleApp.Output;

namespace HabitBreaker.ConsoleApp.Menus;

public sealed class MainMenu : IMenu
{
    private readonly MenuCommands _menuCommands;
    private readonly List<IConsoleCommand> _commands;
    private readonly IConsoleInput _input;
    private readonly IConsoleOutput _output;

    public MainMenu(MenuCommands menuCommands, IConsoleInput input, IConsoleOutput output)
    {
        _menuCommands = menuCommands;
        _commands = _menuCommands.MainMenuCommands();
        _input = input;
        _output = output;
    }

    public async Task<MenuResult> ShowAsync(CancellationToken cancellationToken = default)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            DisplayOptions();

            int? selection = ReadSelection();

            if (selection is null)
            {
                _output.WriteLine("Please enter a valid option.");
                continue;
            }

            IConsoleCommand command = _commands[selection.Value];

            MenuAction action = await command.ExecuteAsync(cancellationToken);

            _output.WriteLine();

            if (action == MenuAction.Exit)
            {
                return MenuResult.Exit;
            }
        }

        return MenuResult.Exit;
    }

    private void DisplayOptions()
    {
        _output.WriteLine("HabitBreaker");
        _output.WriteLine("------------");

        for (int i = 0; i < _commands.Count; i++)
        {
            _output.WriteLine($"{i + 1}. {_commands[i].Name}");
        }

        _output.Write("Choose an option: ");
    }

    private int? ReadSelection()
    {
        string? input = _input.ReadLine();

        if (!int.TryParse(input, out int number))
        {
            return null;
        }

        int index = number - 1;

        return index >= 0 && index < _commands.Count ? index : null;
    }
}
