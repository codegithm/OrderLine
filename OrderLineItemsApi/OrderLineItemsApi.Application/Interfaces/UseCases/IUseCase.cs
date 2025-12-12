using OrderLineItemsApi.Application.Shared;

namespace OrderLineItemsApi.Application.Interfaces.UseCases
{
    public interface IUseCase<TRequest, TResponse>
    {
        Task<Result<TResponse>> ExecuteAsync(TRequest request, CancellationToken cancellationToken = default);
    }

    public interface IUseCase<TResponse>
    {
        Task<Result<TResponse>> ExecuteAsync(CancellationToken cancellationToken = default);
    }
}
