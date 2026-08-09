using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Text.Json.Serialization;
using GestionStages.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<JwtService>();
builder.Services.AddSingleton<UserService>();
builder.Services.AddScoped<AuthService>();

var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException(
        "JWT key is missing."
    );

builder.Services
    .AddAuthentication(
        JwtBearerDefaults.AuthenticationScheme
    )
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,

                ValidIssuer =
                    builder.Configuration["Jwt:Issuer"],

                ValidateAudience = true,

                ValidAudience =
                    builder.Configuration["Jwt:Audience"],

                ValidateLifetime = true,

                ValidateIssuerSigningKey = true,

                IssuerSigningKey =
                    new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(jwtKey)
                    )
            };

        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = context =>
            {
                var userService =
                    context.HttpContext
                        .RequestServices
                        .GetRequiredService<UserService>();

                var userIdValue =
                    context.Principal?
                        .FindFirst(ClaimTypes.NameIdentifier)?
                        .Value
                    ??
                    context.Principal?
                        .FindFirst(JwtRegisteredClaimNames.Sub)?
                        .Value;

                if (
                    !int.TryParse(
                        userIdValue,
                        out var userId
                    )
                )
                {
                    context.Fail(
                        "Identifiant utilisateur invalide."
                    );

                    return Task.CompletedTask;
                }

                var user = userService.GetById(userId);

                if (user is null || !user.IsActive)
                {
                    context.Fail(
                        "Utilisateur inexistant ou désactivé."
                    );

                    return Task.CompletedTask;
                }

                if (
                    context.Principal?.Identity
                    is not ClaimsIdentity identity
                )
                {
                    context.Fail(
                        "Identité utilisateur invalide."
                    );

                    return Task.CompletedTask;
                }

                var oldRoleClaims = identity
                    .FindAll(ClaimTypes.Role)
                    .ToList();

                foreach (var claim in oldRoleClaims)
                {
                    identity.RemoveClaim(claim);
                }

                identity.AddClaim(
                    new Claim(
                        ClaimTypes.Role,
                        user.Role.ToString()
                    )
                );

                return Task.CompletedTask;
            }
        };
    });

builder.Services.AddAuthorization();

builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(
            new JsonStringEnumConverter()
        );
    });

builder.Services.AddOpenApi();

builder.Services.AddCors(options =>
{
    options.AddPolicy("VueApp", policy =>
    {
        policy
            .WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseCors("VueApp");

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();