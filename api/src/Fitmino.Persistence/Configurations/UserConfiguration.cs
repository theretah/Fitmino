using Fitmino.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Fitmino.Persistence.Configurations;

public sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> b)
    {
        b.ToTable("User");
        b.HasKey(x => x.Id);

        b.Property(x => x.Username).HasMaxLength(32).IsRequired();
        b.HasIndex(x => x.Username).IsUnique();
        b.Property(x => x.PasswordHash).HasMaxLength(512).IsRequired();
        b.Property(x => x.Name).HasMaxLength(100).IsRequired();
        b.Property(x => x.Age).IsRequired();
        b.Property(x => x.Gender).HasConversion<string>().HasMaxLength(16).IsRequired();
        b.Property(x => x.Level).HasConversion<string>().HasMaxLength(16).IsRequired();
        b.Property(x => x.Equipment).HasConversion<string>().HasMaxLength(32).IsRequired();
        b.Property(x => x.WeeklyDays).IsRequired();
        b.Property(x => x.Height).HasPrecision(4, 1).IsRequired();
        b.Property(x => x.Weight).HasPrecision(5, 2).IsRequired();
        b.Property(x => x.TargetWeight).HasPrecision(5, 2).IsRequired();
    }
}
