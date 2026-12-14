using Fitmino.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Fitmino.Persistence.Configurations;

public sealed class DailyLogConfiguration : IEntityTypeConfiguration<DailyLog>
{
    public void Configure(EntityTypeBuilder<DailyLog> b)
    {
        b.ToTable("DailyLog");
        b.HasKey(x => x.Id);

        b.HasOne(x => x.User).WithMany(x => x.DailyLogs).HasForeignKey(x => x.UserId);

        b.Property(x => x.UserId).HasMaxLength(128).IsRequired();
        b.HasIndex(x => new { x.UserId, x.Date }).IsUnique();

        b.Property(x => x.Date).IsRequired();
        b.Property(x => x.Weight).HasPrecision(5, 2).IsRequired();
        b.Property(x => x.BodyFat).HasPrecision(4, 1);
        b.Property(x => x.SleepHours).HasPrecision(4, 1);
        b.Property(x => x.Soreness).HasConversion<string>().HasMaxLength(16).IsRequired();
        b.Property(x => x.Notes).HasMaxLength(1000);
    }
}
