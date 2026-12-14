namespace Fitmino.Domain.ValueObjects;

public sealed record AiUsage(
    string Model,
    int PromptTokens,
    int CompletionTokens,
    int TotalTokens,
    decimal Cost
);
