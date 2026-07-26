using HabitBreaker.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HabitBreaker.Infrastructure.Persistence.Configurations;

internal sealed class HabitOccurrenceConfiguration : IEntityTypeConfiguration<HabitOccurrence>
{
    public void Configure(EntityTypeBuilder<HabitOccurrence> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasConversion(
                id => id.Value,
                value => new HabitOccurrenceId(value))
            .ValueGeneratedNever();

        builder.Property(x => x.HabitId)
            .HasConversion(
                id => id.Value,
                value => new HabitId(value))
            .IsRequired();

        builder.Property(x => x.Timestamp)
            .IsRequired();
    }
}
