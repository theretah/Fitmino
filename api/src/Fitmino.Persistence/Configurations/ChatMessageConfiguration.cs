using Fitmino.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Fitmino.Persistence.Configurations;

public sealed class ChatMessageConfiguration
    : IEntityTypeConfiguration<ChatMessage>
{
    public void Configure(EntityTypeBuilder<ChatMessage> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Role)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(x => x.Content)
            .IsRequired();

        builder.HasIndex(x => new
        {
            x.ConversationId,
            x.CreatedAt
        });

        builder.OwnsOne(x => x.Usage, usage =>
        {
            usage.Property(x => x.Model)
                .HasColumnName("Model")
                .HasMaxLength(100);

            usage.Property(x => x.PromptTokens)
                .HasColumnName("PromptTokens");

            usage.Property(x => x.CompletionTokens)
                .HasColumnName("CompletionTokens");

            usage.Property(x => x.TotalTokens)
                .HasColumnName("TotalTokens");

            usage.Property(x => x.Cost)
                .HasColumnName("Cost")
                .HasPrecision(18, 10);
        });
    }
}