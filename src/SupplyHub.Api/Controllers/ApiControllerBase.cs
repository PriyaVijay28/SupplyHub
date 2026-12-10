using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SupplyHub.Application.Common.Results;

namespace SupplyHub.Api.Controllers
{
  
    [ApiController]
    public abstract class ApiControllerBase : ControllerBase
    {
        protected IActionResult ToProblem(Error error)
    {
        var statusCode = error.Type switch
        {
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status400BadRequest
        };

        return Problem(detail: error.Message, statusCode: statusCode);
    }
    }
}
