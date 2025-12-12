using AutoMapper;
using Microsoft.Extensions.Logging;
using OrderLineItemsApi.Application.Interfaces.Repository;
using OrderLineItemsApi.Application.Interfaces.UseCases;
using OrderLineItemsApi.Application.Requests.Products;
using OrderLineItemsApi.Application.Shared;
using OrderLineItemsApi.Domain.Dtos;

namespace OrderLineItemsApi.Application.UseCases.Products
{
    public class GetProductsUseCase : IUseCase<GetProductsRequest, PagedResult<ProductDto>>
    {
        private readonly IProductRepository _productRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<GetProductsUseCase> _logger;

        public GetProductsUseCase(
            IProductRepository productRepository,
            IMapper mapper,
            ILogger<GetProductsUseCase> logger)
        {
            _productRepository = productRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<Result<PagedResult<ProductDto>>> ExecuteAsync(GetProductsRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("Getting products - Page: {Page}, PageSize: {PageSize}, Search: {Search}",
                    request.Page, request.PageSize, request.Search);

                var page = request.Page < 1 ? 1 : request.Page;
                var pageSize = request.PageSize < 1 ? 50 : Math.Min(request.PageSize, 100);

                var (items, totalCount) = await _productRepository.GetPagedAsync(
                    request.Search,
                    page,
                    pageSize,
                    cancellationToken);

                var dtos = _mapper.Map<List<ProductDto>>(items);

                var result = PagedResult<ProductDto>.Create(dtos, totalCount, page, pageSize);

                _logger.LogInformation("Retrieved {Count} products out of {Total}", dtos.Count, totalCount);

                return Result<PagedResult<ProductDto>>.Success(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving products");
                return Result<PagedResult<ProductDto>>.Failure($"An error occurred while retrieving products: {ex.Message}");
            }
        }
    }
}
