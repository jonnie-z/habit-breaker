using HabitBreaker.ConsoleApp.Menus;

namespace HabitBreaker.ConsoleApp.Commands;

public sealed class GenerateSummaryCommand : IConsoleCommand
{
    public string Name => "Generate occurrence summary";



    public Task<MenuAction> ExecuteAsync(CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}
