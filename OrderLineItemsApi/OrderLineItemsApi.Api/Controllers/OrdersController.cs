using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderLineItemsApi.Application.Requests.Orders;
using OrderLineItemsApi.Application.UseCases.Orders;
using OrderLineItemsApi.Domain.Dtos;

namespace OrderLineItemsApi.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class OrdersController : BaseController
    {
        private readonly GetOrderByIdUseCase _getOrderByIdUseCase;
        private readonly GetOrdersUseCase _getOrdersUseCase;
        private readonly CreateOrderUseCase _createOrderUseCase;
        private readonly AddLineItemsUseCase _addLineItemsUseCase;
        private readonly UpdateOrderStatusUseCase _updateOrderStatusUseCase;

        public OrdersController(
            GetOrderByIdUseCase getOrderByIdUseCase,
            GetOrdersUseCase getOrdersUseCase,
            CreateOrderUseCase createOrderUseCase,
            AddLineItemsUseCase addLineItemsUseCase,
            UpdateOrderStatusUseCase updateOrderStatusUseCase)
        {
            _getOrderByIdUseCase = getOrderByIdUseCase;
            _getOrdersUseCase = getOrdersUseCase;
            _createOrderUseCase = createOrderUseCase;
            _addLineItemsUseCase = addLineItemsUseCase;
            _updateOrderStatusUseCase = updateOrderStatusUseCase;
        }

        /// <summary>
        /// Get a specific order by ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
        {
            var result = await _getOrderByIdUseCase.ExecuteAsync(id, cancellationToken);
            return HandleResult(result);
        }

        /// <summary>
        /// Get paginated list of orders with optional filters
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> List(
            [FromQuery] Guid? customerId,
            [FromQuery] string? status,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            [FromQuery] string? sort = "-createdAt",
            CancellationToken cancellationToken = default)
        {
            var result = await _getOrdersUseCase.ExecuteAsync(new GetOrdersRequest
            {
                CustomerId = customerId,
                Status = status,
                Page = page,
                PageSize = pageSize,
                Sort = sort
            }, cancellationToken);

            return HandleResult(result);
        }

        /// <summary>
        /// Create a new order
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] OrderDto request, CancellationToken cancellationToken)
        {
            var result = await _createOrderUseCase.ExecuteAsync(new CreateOrderRequest
            {
                CustomerId = request.CustomerId,
                CurrencyCode = request.CurrencyCode,
                LineItems = request.LineItems
            }, cancellationToken);

            if (!result.IsSuccess)
                return BadRequest(new { message = result.Error });

            return CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value);
        }

        /// <summary>
        /// Add line items to an existing order
        /// </summary>
        [HttpPost("{id}/lineitems")]
        public async Task<IActionResult> AddLineItems(Guid id, [FromBody] List<OrderLineItemDto> lineItems, CancellationToken cancellationToken)
        {
            var result = await _addLineItemsUseCase.ExecuteAsync(new AddLineItemsRequest
            {
                OrderId = id,
                LineItems = lineItems
            }, cancellationToken);

            return HandleResult(result);
        }

        /// <summary>
        /// Update order status
        /// </summary>
        [HttpPut("{id}/status")]
        [AllowAnonymous] // Allow worker service to call without auth
        public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateOrderStatusDto request, CancellationToken cancellationToken)
        {
            var result = await _updateOrderStatusUseCase.ExecuteAsync(new UpdateOrderStatusRequest
            {
                OrderId = id,
                Status = request.Status
            }, cancellationToken);

            return HandleResult(result);
        }
    }

    public class UpdateOrderStatusDto
    {
        public string Status { get; set; } = string.Empty;
    }
}
