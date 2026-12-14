using MediatR;

namespace Fitmino.Application.Messaging;

public interface IQuery<T> : IRequest<Result<T>> { }

public interface IQueryHandler<TQuery, TResponse> : IRequestHandler<TQuery, Result<TResponse>>
    where TQuery : IQuery<TResponse> { }
