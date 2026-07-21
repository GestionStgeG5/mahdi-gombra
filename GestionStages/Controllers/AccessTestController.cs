using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GestionStages.Controllers;

[ApiController]
[Route("api/access-test")]
public class AccessTestController : ControllerBase
{
    // Only RH and Admin can access this route
    [HttpGet("rh")]
    [Authorize(Roles = "RH,Admin")]
    public IActionResult RhAccess()
    {
        return Ok("Access allowed for RH or Admin.");
    }
}