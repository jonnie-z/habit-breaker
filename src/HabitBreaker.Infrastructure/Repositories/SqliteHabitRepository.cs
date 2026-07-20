using HabitBreaker.Domain.Models;
using HabitBreaker.Infrastructure.Interfaces;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace HabitBreaker.Infrastructure.Repositories;

public class SqliteHabitRepository : IHabitRepository
{
    private readonly DbContextOptions<AppDbContext> _contextOptions;

    public SqliteHabitRepository(DbContextOptions<AppDbContext> contextOptions)
    {
        _contextOptions = contextOptions;
        using var context = CreateContext();
        context.Database.EnsureDeleted();
        context.Database.EnsureCreated();
    }

    public SqliteHabitRepository(string connectionString)
    {
        _contextOptions = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connectionString)
            .Options;

        using var context = CreateContext();
        context.Database.EnsureCreated();
    }

    private AppDbContext CreateContext()
    {
        return new AppDbContext(_contextOptions);
    }

    public void Add(HabitModel habit)
    {
        using var context = CreateContext();

        context.Habits.Add(habit);
        context.SaveChanges();
    }

    public List<HabitModel> GetAll()
    {
        using var context = CreateContext();

        return context.Habits.ToList();
    }

    public HabitModel? GetById(Guid id)
    {
        using var context = CreateContext();

        return context.Habits.Find(id);
    }
}
