using System.Text.Json.Nodes;

namespace Fitmino.Infrastructure.Ai.Agent;

public static class ToolSchema
{
    public static JsonObject Object(JsonObject properties, params string[] required) =>
        new()
        {
            ["type"] = "object",
            ["properties"] = properties,
            ["required"] = new JsonArray(
                required.Select(r => (JsonNode)JsonValue.Create(r)!).ToArray()
            ),
            ["additionalProperties"] = false,
        };

    public static JsonObject Str(string description, params string[] allowed)
    {
        var n = new JsonObject { ["type"] = "string", ["description"] = description };
        if (allowed.Length > 0)
            n["enum"] = new JsonArray(
                allowed.Select(a => (JsonNode)JsonValue.Create(a)!).ToArray()
            );
        return n;
    }

    public static JsonObject Int(string description, int min, int max) =>
        new()
        {
            ["type"] = "integer",
            ["description"] = description,
            ["minimum"] = min,
            ["maximum"] = max,
        };

    public static JsonObject Num(string description, decimal min, decimal max) =>
        new()
        {
            ["type"] = "number",
            ["description"] = description,
            ["minimum"] = min,
            ["maximum"] = max,
        };
}
