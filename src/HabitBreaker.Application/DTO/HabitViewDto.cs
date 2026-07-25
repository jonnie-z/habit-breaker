using HabitBreaker.Domain.Models;

namespace HabitBreaker.Application.DTO;

public class HabitViewDto
{
    public HabitId Id { get; private set; }
    public string Name { get; private set; } = string.Empty;

    public HabitViewDto(HabitId id, string name)
    {
        Id = id;
        Name = name;
    }

    public override string ToString()
    {
        return $"{Name}";
    }
}
