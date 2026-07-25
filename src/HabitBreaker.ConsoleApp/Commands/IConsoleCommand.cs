using HabitBreaker.ConsoleApp.Menus;

namespace HabitBreaker.ConsoleApp.Commands;

public interface IConsoleCommand
{
    string Name { get; }

    Task<MenuAction> ExecuteAsync(CancellationToken cancellationToken = default);
}
