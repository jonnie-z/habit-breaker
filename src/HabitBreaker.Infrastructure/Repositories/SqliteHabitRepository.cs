using HabitBreaker.Domain.Models;
using HabitBreaker.Application.Interfaces;
using Microsoft.EntityFrameworkCore;
using HabitBreaker.Infrastructure.Persistence;

namespace HabitBreaker.Infrastructure.Repositories;

public sealed class SqliteHabitRepository : RepositoryBase, IHabitRepository
{
    //TODO: Think about using scoped context in the future (inject context instead of context factory and use IServiceScope when calling HabitService)
    public SqliteHabitRepository(IDbContextFactory<AppDbContext> contextFactory) : base(contextFactory) { }

    public async Task AddAsync(Habit habit, CancellationToken cancellationToken = default)
    {
        await using var context = await ContextFactory.CreateDbContextAsync(cancellationToken);

        context.Habits.Add(habit);

        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<List<Habit>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        await using var context = await ContextFactory.CreateDbContextAsync(cancellationToken);

        return await context.Habits.ToListAsync(cancellationToken);
    }

    public async Task<Habit> GetByIdAsync(HabitId id, CancellationToken cancellationToken = default)
    {
        await using var context = await ContextFactory.CreateDbContextAsync(cancellationToken);

        //return await context.Habits.FindAsync(id, cancellationToken) ?? throw new HabitNotFoundException(id);
        return await context.Habits.FindAsync(id, cancellationToken) ?? throw new HabitNotFoundException(id);
    }

    public async Task<HabitOccurrenceId> RecordOccurrenceAsync(HabitId habitId, DateTimeOffset timestamp, CancellationToken cancellationToken = default)
    {
        await using var context = await ContextFactory.CreateDbContextAsync(cancellationToken);

        Habit habit = await context.Habits
            .Include(x => x.Occurrences)
            .SingleOrDefaultAsync(
                x => x.Id == habitId,
                cancellationToken)
            ?? throw new HabitNotFoundException(habitId);

        HabitOccurrenceId habitOccurrenceId = habit.RecordOccurrence(timestamp);

        await context.SaveChangesAsync(cancellationToken);

        return habitOccurrenceId;
    }

    public async Task<IReadOnlyList<HabitOccurrence>> GetOccurrencesAsync(HabitId habitId, CancellationToken cancellationToken = default)
    {
        await using var context = await ContextFactory.CreateDbContextAsync(cancellationToken);

        var habitOccurrences = await context.HabitOccurrences
            .Where(x => x.HabitId == habitId)
            .ToListAsync(cancellationToken);

        return habitOccurrences.OrderBy(x => x.Timestamp).ToList();
    }

    //public async Task SaveAsync(Habit habit, CancellationToken cancellationToken = default)
    //{
    //    await using var context = await ContextFactory.CreateDbContextAsync(cancellationToken);

    //    var dbHabit = await context.Habits.FindAsync(habit.Id, cancellationToken);


    //    await context.SaveChangesAsync(cancellationToken);
    //}

    public class HabitNotFoundException : Exception
    {
        public HabitNotFoundException()
        {
        }

        public HabitNotFoundException(string? message) : base(message)
        {
        }

        public HabitNotFoundException(string? message, Exception? innerException) : base(message, innerException)
        {
        }

        public HabitNotFoundException(HabitId habitId) : base(habitId.ToString())
        {
        }
    }
}
