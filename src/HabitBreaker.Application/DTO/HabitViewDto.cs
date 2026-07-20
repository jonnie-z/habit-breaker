namespace HabitBreaker.Application.DTO;

public class HabitViewDto
{
    public string? Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public override string ToString()
    {
        return $"{Id} - {Name}";
    }
}
