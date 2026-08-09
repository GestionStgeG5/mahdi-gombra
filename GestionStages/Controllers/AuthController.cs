using System.Security.Claims;
using GestionStages.Models;
using GestionStages.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GestionStages.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;
    private readonly UserService _userService;

    public AuthController(
        AuthService authService,
        UserService userService
    )
    {
        _authService = authService;
        _userService = userService;
    }

    [HttpPost("login")]
    public IActionResult Login(
        [FromBody] LoginRequest request
    )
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
                message =
                    "Email ou mot de passe incorrect"
            });
        }

        return Ok(result);
    }

    [Authorize]
    [HttpGet("me")]
    public IActionResult Me()
    {
        var userIdValue =
            User.FindFirst(
                ClaimTypes.NameIdentifier
            )?.Value;

        if (
            !int.TryParse(
                userIdValue,
                out var userId
            )
        )
        {
            return Unauthorized();
        }

        var user = _userService.GetById(userId);

        if (user is null || !user.IsActive)
        {
            return Unauthorized();
        }

        return Ok(new
        {
            user.Id,
            user.FullName,
            user.Email,
            Role = user.Role.ToString(),
            user.IsActive
        });
    }
}