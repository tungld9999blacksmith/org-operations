using HRM.SharedKernel;
using MediatR;

namespace HRM.Platform.Abstractions.Messaging;

/// <summary>Command of a vertical slice (ADR-014): named `&lt;OperationId&gt;Command`, runs in a transaction.</summary>
public interface ICommand<TResponse> : IRequest<Result<TResponse>>;

/// <summary>Query of a vertical slice: named `&lt;OperationId&gt;Query`, read-only.</summary>
public interface IQuery<TResponse> : IRequest<Result<TResponse>>;
