using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OrderLineItemsApi.Application.Shared;

namespace OrderLineItemsApi.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BaseController : ControllerBase
    {
        protected IActionResult HandleResult<T>(Result<T> result)
        {
            if (result == null)
                return NotFound();

            if (!result.IsSuccess)
                return BadRequest(new { message = result.Error });

            if (result.IsSuccess && string.IsNullOrEmpty(result.Error))
                return Ok(result.Value);

            // Fallback: if IsSuccess but Error is not empty
            return BadRequest(new { message = result.Error });
        }
    }
}
