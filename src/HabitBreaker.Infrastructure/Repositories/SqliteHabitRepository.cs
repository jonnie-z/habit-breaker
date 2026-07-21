using HabitBreaker.Domain.Models;
using HabitBreaker.Infrastructure.Context;
using HabitBreaker.Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HabitBreaker.Infrastructure.Repositories;

public sealed class SqliteHabitRepository : IHabitRepository
{
    private readonly IDbContextFactory<AppDbContext> _contextFactory;

    public SqliteHabitRepository(IDbContextFactory<AppDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task AddAsync(HabitModel habit, CancellationToken cancellationToken = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);

        context.Habits.Add(habit);

        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<List<HabitModel>> GetAllAsync()
    {
        await using var context = await _contextFactory.CreateDbContextAsync();

        return await context.Habits.ToListAsync();
    }

    public async Task<HabitModel?> GetByIdAsync(string id)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();

        return await context.Habits.FindAsync(id);
    }
}
