using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderLineItemsApi.Application.Requests.Customers;
using OrderLineItemsApi.Application.UseCases.Customers;

namespace OrderLineItemsApi.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CustomersController : BaseController
    {
        private readonly GetCustomersUseCase _getCustomersUseCase;
        private readonly GetCustomerByIdUseCase _getCustomerByIdUseCase;
        private readonly CreateCustomerUseCase _createCustomerUseCase;

        public CustomersController(
            GetCustomersUseCase getCustomersUseCase,
            GetCustomerByIdUseCase getCustomerByIdUseCase,
            CreateCustomerUseCase createCustomerUseCase)
        {
            _getCustomersUseCase = getCustomersUseCase;
            _getCustomerByIdUseCase = getCustomerByIdUseCase;
            _createCustomerUseCase = createCustomerUseCase;
        }

        /// <summary>
        /// Create a new customer
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateCustomerRequest request, CancellationToken cancellationToken)
        {
            var result = await _createCustomerUseCase.ExecuteAsync(request, cancellationToken);

            if (!result.IsSuccess)
                return BadRequest(new { message = result.Error });

            return CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value);
        }

        /// <summary>
        /// Get a specific customer by ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
        {
            var result = await _getCustomerByIdUseCase.ExecuteAsync(id, cancellationToken);
            return HandleResult(result);
        }

        /// <summary>
        /// Get paginated list of customers with optional search
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> List([FromQuery] string? search, [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken cancellationToken = default)
        {
            var result = await _getCustomersUseCase.ExecuteAsync(new GetCustomersRequest
            {
                Search = search,
                Page = page,
                PageSize = pageSize
            }, cancellationToken);

            return HandleResult(result);
        }
    }
}
