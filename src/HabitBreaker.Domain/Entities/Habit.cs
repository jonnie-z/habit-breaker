namespace HabitBreaker.Domain.Entities;

public class Habit
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = string.Empty;
}
