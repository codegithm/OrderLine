using AutoMapper;
using Microsoft.Extensions.Logging;
using OrderLineItemsApi.Application.Interfaces.Repository;
using OrderLineItemsApi.Application.Interfaces.UseCases;
using OrderLineItemsApi.Application.Shared;
using OrderLineItemsApi.Domain.Dtos;

namespace OrderLineItemsApi.Application.UseCases.Products
{
    public class GetProductByIdUseCase : IUseCase<Guid, ProductDto>
    {
        private readonly IProductRepository _productRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<GetProductByIdUseCase> _logger;

        public GetProductByIdUseCase(
            IProductRepository productRepository,
            IMapper mapper,
            ILogger<GetProductByIdUseCase> logger)
        {
            _productRepository = productRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<Result<ProductDto>> ExecuteAsync(Guid productId, CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("Getting product by ID: {ProductId}", productId);

                var product = await _productRepository.GetByIdAsync(productId, cancellationToken);

                if (product == null)
                {
                    _logger.LogWarning("Product not found: {ProductId}", productId);
                    return Result<ProductDto>.Failure("Product not found.");
                }

                var dto = _mapper.Map<ProductDto>(product);

                _logger.LogInformation("Product {ProductId} retrieved successfully", productId);

                return Result<ProductDto>.Success(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving product {ProductId}", productId);
                return Result<ProductDto>.Failure($"An error occurred while retrieving the product: {ex.Message}");
            }
        }
    }
}
