using HabitBreaker.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace HabitBreaker.Infrastructure;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<HabitModel> Habits => Set<HabitModel>();

}
