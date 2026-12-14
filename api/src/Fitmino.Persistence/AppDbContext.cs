using Fitmino.Domain.Entities;
using Fitmino.Domain.ValueObjects;
using Fitmino.Persistence.Converters;
using Microsoft.EntityFrameworkCore;

namespace Fitmino.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> User => Set<User>();
    public DbSet<DailyLog> DailyLog => Set<DailyLog>();
    public DbSet<WorkoutPlan> WorkoutPlan => Set<WorkoutPlan>();
    public DbSet<Exercise> Exercise => Set<Exercise>();
    public DbSet<RefreshToken> RefreshToken => Set<RefreshToken>();
    public DbSet<Conversation> Conversation => Set<Conversation>();
    public DbSet<ChatMessage> ChatMessage => Set<ChatMessage>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<Weight>().HaveConversion<WeightConverter>();
        configurationBuilder.Properties<Height>().HaveConversion<HeightConverter>();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
