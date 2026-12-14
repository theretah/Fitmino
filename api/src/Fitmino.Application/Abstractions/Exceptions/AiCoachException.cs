namespace Fitmino.Application.Abstractions;

public sealed class AiCoachException(string message, Exception? inner = null)
    : Exception(message, inner);
