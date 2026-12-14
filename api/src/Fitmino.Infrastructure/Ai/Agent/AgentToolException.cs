namespace Fitmino.Infrastructure.Ai.Agent;

/// <summary>An error whose message is safe to show to the model so it can correct itself or ask the user.</summary>
public sealed class AgentToolException(string message) : Exception(message);
