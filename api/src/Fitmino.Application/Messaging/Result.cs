namespace Fitmino.Application.Messaging;

public record Error(string Message);

public class Result
{
    public Result(bool isSuccess, Error? error)
    {
        Error = error;
        IsSuccess = isSuccess;

        switch (IsSuccess)
        {
            case true when error != null:
                throw new InvalidOperationException();

            case false when error == null:
                throw new InvalidOperationException();
        }
    }

    public Error? Error { get; }

    public bool IsSuccess { get; }

    public static Result Success()
    {
        return new(true, null);
    }

    public static Result Failure(Error error)
    {
        return new(false, error);
    }

    public static Result<T> Success<T>(T value)
    {
        return new(value, true, null);
    }

    public static Result<T> Failure<T>(Error error)
    {
        return new(default, false, error);
    }

    public static implicit operator Result(Error error)
    {
        return Failure(error);
    }
}

public sealed class Result<T> : Result
{
    private readonly T? _value;
    public T? Value =>
        IsSuccess
            ? _value!
            : throw new InvalidOperationException("Cannot access the value in a failed operation.");

    public Result(T? value, bool isSuccess, Error? error)
        : base(isSuccess, error)
    {
        _value = value;
    }

    public static implicit operator Result<T>(T value) => new(value, true, null);

    public static implicit operator Result<T>(Error error) => new(default, false, error);
}
