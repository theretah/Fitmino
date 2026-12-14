using Fitmino.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Fitmino.Persistence.Configurations;

public sealed class WorkoutPlanConfiguration : IEntityTypeConfiguration<WorkoutPlan>
{
    public void Configure(EntityTypeBuilder<WorkoutPlan> b)
    {
        b.ToTable("WorkoutPlan");
        b.HasKey(x => x.Id);

        b.Property(x => x.UserId).HasMaxLength(128).IsRequired();
        b.HasIndex(x => x.UserId);

        b.Property(x => x.PlanTitle).HasMaxLength(200).IsRequired();
        b.Property(x => x.FocusArea).HasMaxLength(200).IsRequired();
        b.Property(x => x.TrendAnalysis).HasMaxLength(4000).IsRequired();
        b.Property(x => x.Warmup).HasMaxLength(4000).IsRequired();

        // Value object stored in the same table
        b.OwnsOne(
            x => x.Nutrition,
            n =>
            {
                n.Property(p => p.Calories).HasMaxLength(200).IsRequired();
                n.Property(p => p.Protein).HasMaxLength(200).IsRequired();
                n.Property(p => p.Recovery).HasMaxLength(1000).IsRequired();
                n.Property(p => p.Advice).HasMaxLength(2000).IsRequired();
            }
        );
        b.Navigation(x => x.Nutrition).IsRequired();

        b.HasMany(x => x.Exercises)
            .WithOne()
            .HasForeignKey(e => e.WorkoutPlanId)
            .OnDelete(DeleteBehavior.Cascade);
        b.Navigation(x => x.Exercises).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
