using System.Text.Json.Nodes;

namespace Fitmino.Infrastructure.Ai.Agent;

public interface IAgentTool
{
    string Name { get; }
    string Description { get; }

    /// <summary>JSON Schema for the arguments.</summary>
    JsonObject Parameters { get; }

    Task<object> ExecuteAsync(ToolArgs args, AgentToolContext context, CancellationToken ct);
}
