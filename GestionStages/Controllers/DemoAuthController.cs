using GestionStages.Enums;
using GestionStages.Models;
using GestionStages.Services;
using Microsoft.AspNetCore.Mvc;

namespace GestionStages.Controllers;

[ApiController]
[Route("api/demo-auth")]
public class DemoAuthController : ControllerBase
{
    // Gives this controller access to the JWT creation service
    private readonly JwtService _jwtService;

    public DemoAuthController(JwtService jwtService)
    {
        _jwtService = jwtService;
    }

    // Example URL:
    // https://localhost:7279/api/demo-auth/token/RH
    [HttpGet("token/{role}")]
    public IActionResult GenerateToken(UserRole role)
    {
        // Creates a temporary test user
        var testUser = new User
        {
            Id = 1,
            Role = role
        };

        // Creates a JWT containing the user's ID and role
        var token = _jwtService.GenerateToken(testUser);

        // Returns the generated token
        return Ok(new
        {
            Role = role.ToString(),
            Token = token
        });
    }
}