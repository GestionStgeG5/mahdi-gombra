using GestionStages.Models;
using GestionStages.Services;
using Microsoft.AspNetCore.Mvc;

namespace GestionStages.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;

    public AuthController(AuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new
            {
                message = "Données invalides",
                errors = ModelState
            });
        }

        var result = _authService.Authenticate(
            request.Email,
            request.Password
        );

        if (result is null)
        {
            return Unauthorized(new
            {
                message = "Email ou mot de passe incorrect"
            });
        }

        return Ok(result);
    }
}