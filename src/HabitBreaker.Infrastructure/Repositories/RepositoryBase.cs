using HabitBreaker.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HabitBreaker.Infrastructure.Repositories;

public abstract class RepositoryBase
{
    protected IDbContextFactory<AppDbContext> ContextFactory { get; }

    protected RepositoryBase(IDbContextFactory<AppDbContext> contextFactory)
    {
        ContextFactory = contextFactory;
    }
}
