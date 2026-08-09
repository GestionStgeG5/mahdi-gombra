using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using GestionStages.Models;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace GestionStages.Services;

public class AuthService
{
    private readonly IConfiguration _configuration;
    private readonly UserService _userService;

    public AuthService(
        IConfiguration configuration,
        UserService userService
    )
    {
        _configuration = configuration;
        _userService = userService;
    }

    public LoginResponse? Authenticate(
        string email,
        string password
    )
    {
        var user = _userService.GetByEmail(email);

        if (user is null || !user.IsActive)
        {
            return null;
        }

        var hashedInput = UserService.HashPassword(password);

        if (user.PasswordHash != hashedInput)
        {
            return null;
        }

        var (token, expiresAt) = GenerateJwtToken(user);

        return new LoginResponse
        {
            Token = token,
            Email = user.Email,
            Role = user.Role.ToString(),
            FullName = user.FullName,
            ExpiresAt = expiresAt
        };
    }

    private (string token, DateTime expiresAt) GenerateJwtToken(
        User user
    )
    {
        var jwtKey = _configuration["Jwt:Key"]
            ?? throw new InvalidOperationException(
                "JWT key missing."
            );

        var jwtIssuer = _configuration["Jwt:Issuer"];
        var jwtAudience = _configuration["Jwt:Audience"];

        var expiryMinutes = int.Parse(
            _configuration["Jwt:ExpiryMinutes"] ?? "60"
        );

        var claims = new List<Claim>
        {
            new Claim(
                JwtRegisteredClaimNames.Sub,
                user.Id.ToString()
            ),

            new Claim(
                JwtRegisteredClaimNames.Email,
                user.Email
            ),

            new Claim(
                ClaimTypes.Role,
                user.Role.ToString()
            ),

            new Claim(
                "fullName",
                user.FullName
            ),

            new Claim(
                JwtRegisteredClaimNames.Jti,
                Guid.NewGuid().ToString()
            )
        };

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(jwtKey)
        );

        var credentials = new SigningCredentials(
            key,
            SecurityAlgorithms.HmacSha256
        );

        var expiresAt = DateTime.UtcNow.AddMinutes(
            expiryMinutes
        );

        var token = new JwtSecurityToken(
            issuer: jwtIssuer,
            audience: jwtAudience,
            claims: claims,
            expires: expiresAt,
            signingCredentials: credentials
        );

        return (
            new JwtSecurityTokenHandler().WriteToken(token),
            expiresAt
        );
    }
}