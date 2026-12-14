using System.Globalization;
using System.Text.Json;

namespace Fitmino.Infrastructure.Ai.Agent;

public sealed class ToolArgs
{
    private readonly JsonElement _root;

    private ToolArgs(JsonElement root) => _root = root;

    public static ToolArgs Parse(string json)
    {
        using var doc = JsonDocument.Parse(string.IsNullOrWhiteSpace(json) ? "{}" : json);
        if (doc.RootElement.ValueKind != JsonValueKind.Object)
            throw new AgentToolException("Arguments must be a JSON object.");
        return new ToolArgs(doc.RootElement.Clone());
    }

    private bool TryGet(string name, out JsonElement value)
    {
        if (_root.TryGetProperty(name, out value) && value.ValueKind != JsonValueKind.Null)
            return true;
        value = default;
        return false;
    }

    public string? Str(string name)
    {
        if (!TryGet(name, out var v))
            return null;
        if (v.ValueKind != JsonValueKind.String)
            throw new AgentToolException($"'{name}' must be a string.");
        var s = v.GetString()?.Trim();
        return string.IsNullOrEmpty(s) ? null : s;
    }

    public int? Int(string name)
    {
        if (!TryGet(name, out var v))
            return null;
        if (v.ValueKind == JsonValueKind.Number && v.TryGetInt32(out var i))
            return i;
        throw new AgentToolException($"'{name}' must be an integer.");
    }

    public decimal? Dec(string name)
    {
        if (!TryGet(name, out var v))
            return null;
        if (v.ValueKind == JsonValueKind.Number && v.TryGetDecimal(out var d))
            return d;
        throw new AgentToolException($"'{name}' must be a number.");
    }

    public DateOnly? DateVal(string name)
    {
        var s = Str(name);
        if (s is null)
            return null;
        if (
            DateOnly.TryParseExact(
                s,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var d
            )
        )
            return d;
        throw new AgentToolException($"'{name}' must be a date formatted yyyy-MM-dd.");
    }

    public Guid? GuidVal(string name)
    {
        var s = Str(name);
        if (s is null)
            return null;
        if (Guid.TryParse(s, out var g))
            return g;
        throw new AgentToolException($"'{name}' must be a valid id.");
    }

    public TEnum? EnumVal<TEnum>(string name)
        where TEnum : struct, Enum
    {
        var s = Str(name);
        if (s is null)
            return null;
        if (
            !char.IsDigit(s[0])
            && Enum.TryParse<TEnum>(s, ignoreCase: true, out var e)
            && Enum.IsDefined(e)
        )
            return e;
        throw new AgentToolException(
            $"'{name}' must be one of: {string.Join(", ", Enum.GetNames<TEnum>())}."
        );
    }

    public static T Required<T>(string name, T? value)
        where T : struct =>
        value
        ?? throw new AgentToolException(
            $"'{name}' is required. Ask the user for it; do not guess."
        );

    public static T? InRange<T>(string name, T? value, T min, T max)
        where T : struct, IComparable<T>
    {
        if (value is { } v && (v.CompareTo(min) < 0 || v.CompareTo(max) > 0))
            throw new AgentToolException($"'{name}' must be between {min} and {max}.");
        return value;
    }

    /// <summary>Order- and case-insensitive canonical form, so a re-issued call matches the proposed one.</summary>
    public string Fingerprint()
    {
        var parts = new List<string>();
        foreach (
            var p in _root.EnumerateObject().OrderBy(p => p.Name, StringComparer.OrdinalIgnoreCase)
        )
        {
            var text = p.Value.ValueKind switch
            {
                JsonValueKind.String => p.Value.GetString()?.Trim().ToLowerInvariant(),
                JsonValueKind.Number => p.Value.TryGetDecimal(out var d)
                    ? d.ToString("0.####", CultureInfo.InvariantCulture)
                    : p.Value.GetRawText(),
                JsonValueKind.True => "true",
                JsonValueKind.False => "false",
                _ => null,
            };
            if (!string.IsNullOrEmpty(text))
                parts.Add($"{p.Name.ToLowerInvariant()}={text}");
        }
        return string.Join("&", parts);
    }
}
