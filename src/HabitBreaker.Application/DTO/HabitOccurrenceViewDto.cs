using HabitBreaker.Domain.Models;

namespace HabitBreaker.Application.DTO;

public sealed class HabitOccurrenceViewDto
{
    public HabitOccurrenceId Id { get; private set; }
    public string Timestamp { get; private set; } = string.Empty;

    public HabitOccurrenceViewDto(HabitOccurrenceId id, string timestamp)
    {
        Id = id;
        Timestamp = timestamp;
    }

    public override string ToString()
    {
        return $"{Timestamp}";
    }
}
