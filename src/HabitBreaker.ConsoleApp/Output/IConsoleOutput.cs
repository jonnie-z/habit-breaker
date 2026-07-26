namespace HabitBreaker.ConsoleApp.Output;

public interface IConsoleOutput
{
    void Write(string output);
    void WriteLine();
    void WriteLine(string output);
}
