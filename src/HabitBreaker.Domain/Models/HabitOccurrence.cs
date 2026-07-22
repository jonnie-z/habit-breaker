namespace HabitBreaker.Domain.Models;

public class HabitOccurrence
{
    public HabitOccurrenceId Id { get; }
    public DateTimeOffset Timestamp { get; private set; }

    public HabitId HabitId { get; private set; }

    private HabitOccurrence() { }

    public HabitOccurrence(DateTimeOffset timestamp, HabitId habitId)
    {
        Id = new HabitOccurrenceId(Guid.NewGuid());
        HabitId = habitId;
        AdjustTimestamp(timestamp);
    }

    public void AdjustTimestamp(DateTimeOffset timestamp)
    {
        Timestamp = timestamp;
    }
}
