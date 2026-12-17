using Microsoft.AspNetCore.Mvc;
using Projektijuhtimine.Application.Infrastructure.Results;
namespace Projektijuhtimine.WebAPI.Controllers;
[ApiController]
[Route("api/[controller]")]
public abstract class ApiControllerBase : ControllerBase
{
    protected IActionResult Result(OperationResult result) => result.HasErrors ? BadRequest(result) : Ok(result);
    protected IActionResult Result<T>(OperationResult<T> result)
    {
        if (result is null) return NotFound();
        if (result.HasErrors) return BadRequest(result);
        if (result.Value is null) return NotFound();
        return Ok(result);
    }
}
