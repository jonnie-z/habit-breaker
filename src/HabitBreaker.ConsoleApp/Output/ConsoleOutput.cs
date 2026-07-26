namespace HabitBreaker.ConsoleApp.Output;

public sealed class ConsoleOutput : IConsoleOutput
{
    public void Write(string output) => Console.Write(output);

    public void WriteLine() => WriteLine(string.Empty);

    public void WriteLine(string output) => Console.WriteLine(output);
}
