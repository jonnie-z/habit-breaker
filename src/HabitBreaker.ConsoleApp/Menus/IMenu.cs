namespace HabitBreaker.ConsoleApp.Menus;

public interface IMenu
{
    Task<MenuResult> ShowAsync(CancellationToken cancellationToken = default);
}
