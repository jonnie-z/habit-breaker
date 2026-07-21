namespace HabitBreaker.Domain.Settings;

public class HabitSettings
{
    public TimeOnly DefaultDayStart { get; init; } = new(4, 0);
    public DayOfWeek FirstDayOfWeek { get; init; } = DayOfWeek.Monday;
    public bool AllowRetroactiveEntries { get; init; } = true;
    public int MaximumHistoryDays { get; init; } = 365;
    public RestartMode DefaultTaperRestartMode { get; init; } = RestartMode.RestartCurrentLevel;
}

public enum RestartMode
{
    RestartCurrentLevel,
    RestartLevel1,
    IgnoreRestart
}