using GestionStages.Enums;
using GestionStages.Models;
using GestionStages.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GestionStages.Controllers;

[ApiController]
[Route("api/admin/utilisateurs")]
[Authorize(Roles = "Admin")]
public class AdminUsersController : ControllerBase
{
    private readonly UserService _userService;

    public AdminUsersController(UserService userService)
    {
        _userService = userService;
    }

    // READ: list and search users
    [HttpGet]
    public IActionResult GetAll([FromQuery] string? search)
    {
        var users = _userService.GetAll().AsEnumerable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var value = search.Trim();

            users = users.Where(user =>
                user.FullName.Contains(
                    value,
                    StringComparison.OrdinalIgnoreCase
                )
                ||
                user.Email.Contains(
                    value,
                    StringComparison.OrdinalIgnoreCase
                )
            );
        }

        var result = users
            .OrderBy(user => user.FullName)
            .Select(ToResponse);

        return Ok(result);
    }

    // READ: get one user
    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var user = _userService.GetById(id);

        if (user is null)
        {
            return NotFound(new
            {
                message = "Utilisateur introuvable."
            });
        }

        return Ok(ToResponse(user));
    }

    // CREATE
    [HttpPost]
    public IActionResult Create(
        [FromBody] CreateUserRequest request
    )
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new
            {
                message = "Les informations sont invalides.",
                errors = ModelState
            });
        }

        if (!Enum.IsDefined(typeof(UserRole), request.Role))
        {
            return BadRequest(new
            {
                message = "Le rôle sélectionné est invalide."
            });
        }

        var email = request.Email.Trim().ToLowerInvariant();

        if (_userService.GetByEmail(email) is not null)
        {
            return Conflict(new
            {
                message = "Un utilisateur avec cet email existe déjà."
            });
        }

        var temporaryPassword =
            string.IsNullOrWhiteSpace(request.Password)
                ? "ChangeMe123!"
                : request.Password;

        var user = new User
        {
            Id = _userService.GetNextId(),
            FullName = request.FullName.Trim(),
            Email = email,
            PasswordHash = UserService.HashPassword(
                temporaryPassword
            ),
            Role = request.Role,
            IsActive = true
        };

        _userService.Add(user);

        return CreatedAtAction(
            nameof(GetById),
            new { id = user.Id },
            new
            {
                message = "Utilisateur créé avec succès.",
                temporaryPassword,
                user = ToResponse(user)
            }
        );
    }

    // UPDATE: details, role and status
    [HttpPut("{id:int}")]
    public IActionResult Update(
        int id,
        [FromBody] UpdateUserRequest request
    )
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new
            {
                message = "Les informations sont invalides.",
                errors = ModelState
            });
        }

        if (!Enum.IsDefined(typeof(UserRole), request.Role))
        {
            return BadRequest(new
            {
                message = "Le rôle sélectionné est invalide."
            });
        }

        var user = _userService.GetById(id);

        if (user is null)
        {
            return NotFound(new
            {
                message = "Utilisateur introuvable."
            });
        }

        var email = request.Email.Trim().ToLowerInvariant();

        var userWithSameEmail =
            _userService.GetByEmail(email);

        if (
            userWithSameEmail is not null
            && userWithSameEmail.Id != id
        )
        {
            return Conflict(new
            {
                message = "Cet email est déjà utilisé."
            });
        }

        user.FullName = request.FullName.Trim();
        user.Email = email;
        user.Role = request.Role;
        user.IsActive = request.IsActive;

        return Ok(new
        {
            message = "Utilisateur modifié avec succès.",
            user = ToResponse(user)
        });
    }

    // UPDATE: activate or deactivate account
    [HttpPatch("{id:int}/statut")]
    public IActionResult ToggleStatus(int id)
    {
        var user = _userService.GetById(id);

        if (user is null)
        {
            return NotFound(new
            {
                message = "Utilisateur introuvable."
            });
        }

        user.IsActive = !user.IsActive;

        return Ok(new
        {
            message = user.IsActive
                ? "Compte activé avec succès."
                : "Compte désactivé avec succès.",

            user = ToResponse(user)
        });
    }

    // UPDATE: manually reset password
    [HttpPut("{id:int}/reset-password")]
    public IActionResult ResetPassword(
        int id,
        [FromBody] ResetPasswordRequest request
    )
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new
            {
                message = "Le nouveau mot de passe est invalide.",
                errors = ModelState
            });
        }

        var user = _userService.GetById(id);

        if (user is null)
        {
            return NotFound(new
            {
                message = "Utilisateur introuvable."
            });
        }

        user.PasswordHash = UserService.HashPassword(
            request.NewPassword
        );

        return Ok(new
        {
            message = "Mot de passe réinitialisé avec succès."
        });
    }

    // DELETE
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var deleted = _userService.Delete(id);

        if (!deleted)
        {
            return NotFound(new
            {
                message = "Utilisateur introuvable."
            });
        }

        return Ok(new
        {
            message = "Utilisateur supprimé avec succès."
        });
    }

    private static object ToResponse(User user)
    {
        return new
        {
            user.Id,
            user.FullName,
            user.Email,
            Role = user.Role.ToString(),
            user.IsActive
        };
    }
}