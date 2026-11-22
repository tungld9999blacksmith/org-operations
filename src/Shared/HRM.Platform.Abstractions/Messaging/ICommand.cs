using HRM.SharedKernel;
using MediatR;

namespace HRM.Platform.Abstractions.Messaging;

/// <summary>Command của một vertical slice (ADR-014): tên `&lt;OperationId&gt;Command`, chạy trong transaction.</summary>
public interface ICommand<TResponse> : IRequest<Result<TResponse>>;

/// <summary>Query của một vertical slice: tên `&lt;OperationId&gt;Query`, chỉ đọc.</summary>
public interface IQuery<TResponse> : IRequest<Result<TResponse>>;
