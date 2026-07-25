using HabitBreaker.Domain.Models;

namespace HabitBreaker.Application.Abstractions;

public class HabitNotFoundException : Exception
{
    public HabitNotFoundException()
    {
    }

    public HabitNotFoundException(string? message) : base(message)
    {
    }

    public HabitNotFoundException(string? message, Exception? innerException) : base(message, innerException)
    {
    }

    public HabitNotFoundException(HabitId habitId) : base(habitId.ToString())
    {
    }
}