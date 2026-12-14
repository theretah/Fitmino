using MediatR;

namespace Fitmino.Application.Messaging;

public interface ICommand : IRequest<Result> { }

public interface ICommandHandler<TCommand> : IRequestHandler<TCommand, Result>
    where TCommand : ICommand { }

public interface ICommand<T> : IRequest<Result<T>> { }

public interface ICommandHandler<TCommand, TResponse> : IRequestHandler<TCommand, Result<TResponse>>
    where TCommand : ICommand<TResponse> { }
