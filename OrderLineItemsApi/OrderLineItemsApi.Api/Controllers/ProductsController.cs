using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderLineItemsApi.Application.Requests.Products;
using OrderLineItemsApi.Application.UseCases.Products;

namespace OrderLineItemsApi.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProductsController : BaseController
    {
        private readonly GetProductsUseCase _getProductsUseCase;
        private readonly GetProductByIdUseCase _getProductByIdUseCase;
        private readonly GetProductBySkuUseCase _getProductBySkuUseCase;

        public ProductsController(
            GetProductsUseCase getProductsUseCase,
            GetProductByIdUseCase getProductByIdUseCase,
            GetProductBySkuUseCase getProductBySkuUseCase)
        {
            _getProductsUseCase = getProductsUseCase;
            _getProductByIdUseCase = getProductByIdUseCase;
            _getProductBySkuUseCase = getProductBySkuUseCase;
        }

        /// <summary>
        /// Get all products with optional search and pagination
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] string? search = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 50,
            CancellationToken cancellationToken = default)
        {
            var result = await _getProductsUseCase.ExecuteAsync(new GetProductsRequest
            {
                Search = search,
                Page = page,
                PageSize = pageSize
            }, cancellationToken);

            return HandleResult(result);
        }

        /// <summary>
        /// Get a specific product by ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
        {
            var result = await _getProductByIdUseCase.ExecuteAsync(id, cancellationToken);
            return HandleResult(result);
        }

        /// <summary>
        /// Get a specific product by SKU
        /// </summary>
        [HttpGet("sku/{sku}")]
        public async Task<IActionResult> GetBySku(string sku, CancellationToken cancellationToken)
        {
            var result = await _getProductBySkuUseCase.ExecuteAsync(sku, cancellationToken);
            return HandleResult(result);
        }
    }
}
