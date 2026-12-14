using System.Collections.Concurrent;

namespace Fitmino.Infrastructure.Ai.Agent;

/// <summary>Tracks "preview shown, waiting for the user" state for ConfirmedWriteTool.</summary>
public sealed class PendingActionStore(TimeProvider clock)
{
    private static readonly TimeSpan Ttl = TimeSpan.FromMinutes(10);

    private readonly ConcurrentDictionary<
        string,
        (Guid RequestId, DateTimeOffset Expires)
    > _pending = new();

    private static string Key(Guid userId, string tool, string fingerprint) =>
        $"{userId:N}|{tool}|{fingerprint}";

    public bool TryConfirm(Guid userId, string tool, string fingerprint, Guid requestId)
    {
        Purge();
        var key = Key(userId, tool, fingerprint);
        return _pending.TryGetValue(key, out var p)
            && p.RequestId != requestId
            && p.Expires > clock.GetUtcNow()
            && _pending.TryRemove(key, out _);
    }

    public void Propose(Guid userId, string tool, string fingerprint, Guid requestId)
    {
        var expires = clock.GetUtcNow().Add(Ttl);
        _pending.AddOrUpdate(
            Key(userId, tool, fingerprint),
            _ => (requestId, expires),
            // Repeating the call inside the same request must not push the proposal forward.
            (_, existing) => existing.RequestId == requestId ? existing : (requestId, expires)
        );
    }

    private void Purge()
    {
        var now = clock.GetUtcNow();
        foreach (var kv in _pending)
            if (kv.Value.Expires <= now)
                _pending.TryRemove(kv.Key, out _);
    }
}
