using AutoMapper;
using Microsoft.Extensions.Logging;
using OrderLineItemsApi.Application.Interfaces.Repository;
using OrderLineItemsApi.Application.Interfaces.UseCases;
using OrderLineItemsApi.Application.Shared;
using OrderLineItemsApi.Domain.Dtos;

namespace OrderLineItemsApi.Application.UseCases.Products
{
    public class GetProductBySkuUseCase : IUseCase<string, ProductDto>
    {
        private readonly IProductRepository _productRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<GetProductBySkuUseCase> _logger;

        public GetProductBySkuUseCase(
            IProductRepository productRepository,
            IMapper mapper,
            ILogger<GetProductBySkuUseCase> logger)
        {
            _productRepository = productRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<Result<ProductDto>> ExecuteAsync(string sku, CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("Getting product by SKU: {Sku}", sku);

                if (string.IsNullOrWhiteSpace(sku))
                {
                    _logger.LogWarning("Get product by SKU failed: SKU is required");
                    return Result<ProductDto>.Failure("SKU is required.");
                }

                var product = await _productRepository.GetBySkuAsync(sku, cancellationToken);

                if (product == null)
                {
                    _logger.LogWarning("Product not found by SKU: {Sku}", sku);
                    return Result<ProductDto>.Failure("Product not found.");
                }

                var dto = _mapper.Map<ProductDto>(product);

                _logger.LogInformation("Product {Sku} retrieved successfully", sku);

                return Result<ProductDto>.Success(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving product by SKU: {Sku}", sku);
                return Result<ProductDto>.Failure($"An error occurred while retrieving the product: {ex.Message}");
            }
        }
    }
}
