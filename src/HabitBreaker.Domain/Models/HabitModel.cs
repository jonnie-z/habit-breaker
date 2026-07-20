namespace HabitBreaker.Domain.Models;

public class HabitModel
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = string.Empty;
}
