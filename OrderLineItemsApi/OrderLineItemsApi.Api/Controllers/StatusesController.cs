using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderLineItemsApi.Application.UseCases.Statuses;

namespace OrderLineItemsApi.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class StatusesController : BaseController
    {
        private readonly GetStatusesUseCase _getStatusesUseCase;
        private readonly GetStatusByIdUseCase _getStatusByIdUseCase;

        public StatusesController(
            GetStatusesUseCase getStatusesUseCase,
            GetStatusByIdUseCase getStatusByIdUseCase)
        {
            _getStatusesUseCase = getStatusesUseCase;
            _getStatusByIdUseCase = getStatusByIdUseCase;
        }

        /// <summary>
        /// Get all order statuses
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var result = await _getStatusesUseCase.ExecuteAsync(cancellationToken);
            return HandleResult(result);
        }

        /// <summary>
        /// Get a specific order status by ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var result = await _getStatusByIdUseCase.ExecuteAsync(id, cancellationToken);
            return HandleResult(result);
        }
    }
}
