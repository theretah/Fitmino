using Fitmino.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Fitmino.Persistence.Configurations;

public sealed class ExerciseConfiguration : IEntityTypeConfiguration<Exercise>
{
    public void Configure(EntityTypeBuilder<Exercise> b)
    {
        b.ToTable("Exercise");
        b.HasKey(x => x.Id);

        b.Property(x => x.Name).HasMaxLength(200).IsRequired();
        b.Property(x => x.Muscle).HasMaxLength(200).IsRequired();
        b.Property(x => x.Reps).HasMaxLength(100).IsRequired();
        b.Property(x => x.Intensity).HasMaxLength(100).IsRequired();
        b.Property(x => x.Tip).HasMaxLength(2000).IsRequired();
        b.HasIndex(x => new { x.WorkoutPlanId, x.Order });
    }
}
