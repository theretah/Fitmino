using System.Text.Json.Nodes;

namespace Fitmino.Infrastructure.Ai.Agent;

/// <summary>
/// Base class for tools that modify existing data. The first call only returns a preview; the change
/// is applied only when the same call is repeated in a LATER chat request (i.e. after the user has
/// seen the preview and answered). The model cannot confirm its own change within one request.
/// </summary>
public abstract class ConfirmedWriteTool(PendingActionStore pending) : IAgentTool
{
    public abstract string Name { get; }
    public abstract string Description { get; }
    public abstract JsonObject Parameters { get; }

    protected abstract Task<PreparedChange> PrepareAsync(
        ToolArgs args,
        AgentToolContext context,
        CancellationToken ct
    );

    public async Task<object> ExecuteAsync(
        ToolArgs args,
        AgentToolContext context,
        CancellationToken ct
    )
    {
        // Validates arguments and loads data; throws AgentToolException on bad input.
        var change = await PrepareAsync(args, context, ct);

        var fingerprint = args.Fingerprint();
        if (pending.TryConfirm(context.User.Id, Name, fingerprint, context.RequestId))
            return await change.Commit();

        pending.Propose(context.User.Id, Name, fingerprint, context.RequestId);
        return new
        {
            status = "confirmation_required",
            changed = false,
            pendingChange = change.Preview,
            instruction = "Nothing has been changed yet. Tell the user exactly what will change and ask them to confirm. "
                + "Only after the user confirms in their next message, call this tool again with exactly the same arguments.",
        };
    }
}
