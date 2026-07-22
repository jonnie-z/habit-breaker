namespace HabitBreaker.Application.DTO;

public class HabitViewDto
{
    public string? Id { get; private set; }
    public string Name { get; private set; } = string.Empty;

    public HabitViewDto(string id, string name)
    {
        Id = id;
        Name = name;
    }

    public override string ToString()
    {
        return $"{Id} - {Name}";
    }
}
