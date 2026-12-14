namespace Fitmino.Infrastructure.Ai.GptLuna;

public sealed class GptLunaOptions : IAiOptions
{
    public string ApiKey { get; set; } = string.Empty;
    public string Model { get; set; } = "gpt-6-luna";
    public string BaseUrl { get; set; } = string.Empty;
    public int MaxRetries { get; set; } = 3;
    public int TimeoutSeconds { get; set; } = 60;
    public decimal InputPricePerMillionTokens { get; set; }
    public decimal OutputPricePerMillionTokens { get; set; }
    public bool EnableAgentTools { get; set; } = true;
    public int MaxAgentSteps { get; set; } = 6;
}
