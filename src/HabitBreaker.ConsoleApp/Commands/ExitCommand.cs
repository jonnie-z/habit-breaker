using HabitBreaker.ConsoleApp.Menus;

namespace HabitBreaker.ConsoleApp.Commands;

public sealed class ExitCommand : IConsoleCommand
{
    public string Name => "Exit";

    public Task<MenuAction> ExecuteAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult(MenuAction.Exit);
    }
}
