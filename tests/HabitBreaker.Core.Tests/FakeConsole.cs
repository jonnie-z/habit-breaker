using HabitBreaker.ConsoleApp.Input;
using HabitBreaker.ConsoleApp.Output;
using System.Text;

namespace HabitBreaker.Core.Tests;

public sealed class FakeConsole : IConsoleInput, IConsoleOutput
{
    private readonly Queue<string> _input;
    private readonly StringBuilder _output = new();

    public FakeConsole(params string[] input)
    {
        _input = new Queue<string>(input);
    }

    public string? ReadLine() => _input.Count > 0 ? _input.Dequeue() : null;

    public void Write(string output) => _output.Append(output);

    public void WriteLine() => WriteLine(string.Empty);

    public void WriteLine(string output) => _output.AppendLine(output);

    public override string ToString() => _output.ToString();
}
