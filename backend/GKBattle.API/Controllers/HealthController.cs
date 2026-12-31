using Microsoft.AspNetCore.Mvc;

namespace GKBattle.API.Controllers;

[ApiController]
[Route("api/health")]
public sealed class HealthController : ControllerBase
{
    [HttpGet]
    [Produces("application/json")]
    [ProducesResponseType(typeof(HealthResponse), StatusCodes.Status200OK)]
    public ActionResult<HealthResponse> Get()
    {
        return Ok(new HealthResponse("GKBattle", "ok"));
    }
}

public sealed record HealthResponse(string Application, string Status);
