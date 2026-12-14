namespace Fitmino.Infrastructure.Ai;

public interface IAiOptions
{
    string ApiKey { get; set; }
    string Model { get; set; }
    string BaseUrl { get; set; }
    int MaxRetries { get; set; }
    int TimeoutSeconds { get; set; }
    decimal InputPricePerMillionTokens { get; set; }
    decimal OutputPricePerMillionTokens { get; set; }
    bool EnableAgentTools { get; set; }
    int MaxAgentSteps { get; set; }
}
