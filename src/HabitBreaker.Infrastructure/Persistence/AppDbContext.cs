using HabitBreaker.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace HabitBreaker.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Habit> Habits => Set<Habit>();

    public DbSet<HabitOccurrence> HabitOccurrences => Set<HabitOccurrence>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }

}
