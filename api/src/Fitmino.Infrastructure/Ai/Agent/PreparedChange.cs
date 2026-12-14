namespace Fitmino.Infrastructure.Ai.Agent;

public sealed record PreparedChange(string Preview, Func<Task<object>> Commit);
