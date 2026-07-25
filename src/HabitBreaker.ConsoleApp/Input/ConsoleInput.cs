namespace HabitBreaker.ConsoleApp.Input;

public sealed class ConsoleInput : IConsoleInput
{
    public string? ReadLine() => Console.ReadLine();
}
