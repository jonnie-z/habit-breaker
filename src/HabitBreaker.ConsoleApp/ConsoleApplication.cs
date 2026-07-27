using HabitBreaker.Application.Interfaces;
using HabitBreaker.ConsoleApp.Menus;
using HabitBreaker.Domain.Settings;

namespace HabitBreaker.ConsoleApp;

public sealed class ConsoleApplication(MainMenu mainMenu)
{
    private readonly MainMenu _mainMenu = mainMenu;

    public async Task RunAsync(CancellationToken cancellationToken = default)
    {
        Console.WriteLine("======HABITBREAKER======");
        bool exitRequested = false;

        while (!exitRequested)
        {
            var menuResult = await _mainMenu.ShowAsync(cancellationToken);

            if (menuResult == MenuResult.Exit)
            {
                exitRequested = true;
            }
        }
    }
}
