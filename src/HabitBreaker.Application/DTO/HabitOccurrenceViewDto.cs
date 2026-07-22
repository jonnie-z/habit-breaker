namespace HabitBreaker.Application.DTO;

public sealed class HabitOccurrenceViewDto
{
    public string Timestamp { get; private set; } = string.Empty;

    public HabitOccurrenceViewDto(string timestamp)
    {
        Timestamp = timestamp;
    }
}
