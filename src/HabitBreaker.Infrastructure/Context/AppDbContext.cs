using HabitBreaker.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HabitBreaker.Infrastructure.Context;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Habit> Habits => Set<Habit>();

}
