namespace HabitBreaker.ConsoleApp.Menus;

public sealed class HabitMenu : IMenu
{
    public Task<MenuResult> ShowAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult(MenuResult.Back);
    }
}
