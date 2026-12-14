using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using Fitmino.Application.Abstractions;
using Microsoft.Extensions.Logging;

namespace Fitmino.Infrastructure.Ai.Agent;

public sealed class AgentToolRegistry(IEnumerable<IAgentTool> tools)
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() },
    };

    private readonly Dictionary<string, IAgentTool> _tools = tools.ToDictionary(
        t => t.Name,
        StringComparer.Ordinal
    );

    public bool Any => _tools.Count > 0;

    public JsonArray BuildDefinitions()
    {
        var array = new JsonArray();
        foreach (var t in _tools.Values)
        {
            array.Add(
                new JsonObject
                {
                    ["type"] = "function",
                    ["function"] = new JsonObject
                    {
                        ["name"] = t.Name,
                        ["description"] = t.Description,
                        ["parameters"] = t.Parameters.DeepClone(),
                    },
                }
            );
        }
        return array;
    }

    /// <summary>Runs a tool and always returns JSON text for the model; failures become {"error": ...}.</summary>
    public async Task<string> ExecuteAsync(
        string name,
        string argumentsJson,
        AgentToolContext context,
        ILogger logger,
        CancellationToken ct
    )
    {
        if (!_tools.TryGetValue(name, out var tool))
            return Error($"Unknown tool '{name}'.");

        var sw = Stopwatch.StartNew();
        try
        {
            var args = ToolArgs.Parse(argumentsJson);
            var result = await tool.ExecuteAsync(args, context, ct);
            logger.LogInformation(
                "Agent tool {Tool} succeeded in {Ms} ms",
                name,
                sw.ElapsedMilliseconds
            );
            return JsonSerializer.Serialize(result, JsonOptions);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            throw;
        }
        catch (AgentToolException ex)
        {
            logger.LogWarning("Agent tool {Tool} rejected input: {Message}", name, ex.Message);
            return Error(ex.Message);
        }
        catch (JsonException)
        {
            return Error("Arguments were not valid JSON.");
        }
        catch (ArgumentException ex)
        {
            logger.LogWarning("Agent tool {Tool} failed validation: {Message}", name, ex.Message);
            return Error(ex.Message);
        }
        catch (AiCoachException ex)
        {
            logger.LogWarning(ex, "Agent tool {Tool} failed in the AI provider", name);
            return Error(
                "The AI service failed while running this tool. Tell the user to try again shortly."
            );
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Agent tool {Tool} failed unexpectedly", name);
            return Error("The tool failed unexpectedly. Tell the user it could not be completed.");
        }
    }

    private static string Error(string message) =>
        JsonSerializer.Serialize(new { error = message });
}
