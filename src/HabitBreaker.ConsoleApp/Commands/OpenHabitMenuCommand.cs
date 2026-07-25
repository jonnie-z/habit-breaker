using HabitBreaker.ConsoleApp.Menus;

namespace HabitBreaker.ConsoleApp.Commands;

public sealed class OpenHabitMenuCommand : IConsoleCommand
{
    private readonly HabitMenu _habitMenu = new();

    public string Name => "Select a habit";

    public async Task<MenuAction> ExecuteAsync(CancellationToken cancellationToken = default)
    {
        await _habitMenu.ShowAsync(cancellationToken);
        return MenuAction.Continue;
    }
}