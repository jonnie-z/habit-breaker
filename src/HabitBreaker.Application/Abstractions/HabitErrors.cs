namespace HabitBreaker.Application.Abstractions;

public static class HabitErrors
{
    public static readonly Error NotFound = new("Habit.NotFound", "The requested habit does not exist.");
    public static readonly Error DuplicateName = new("Habit.DuplicateName", "A habit with that name already exists.");
    public static readonly Error EmptyName = new("Habit.EmptyName", "Habit name cannot be empty.");
}
