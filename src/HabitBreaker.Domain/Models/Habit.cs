namespace HabitBreaker.Domain.Models;

public sealed class Habit
{
    private readonly List<HabitOccurrence> _occurrences = [];

    public HabitId Id { get; private set; }
    public string Name { get; private set; } = string.Empty;

    public IReadOnlyCollection<HabitOccurrence> Occurrences => _occurrences;

    private Habit() { }

    public Habit(string name)
    {
        Id = new HabitId(Guid.NewGuid());
        Rename(name);
    }

    public void Rename(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException(
                "A habit must have a name.",
                nameof(name));
        }

        Name = name.Trim();
    }

    public HabitOccurrenceId RecordOccurrence(DateTimeOffset dateTimeOffset)
    {
        HabitOccurrence habitOccurrence = new(dateTimeOffset, Id);
        _occurrences.Add(habitOccurrence);

        return habitOccurrence.Id;
    }
}
