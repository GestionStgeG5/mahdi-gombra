using System.Security.Cryptography;
using System.Text;
using GestionStages.Enums;
using GestionStages.Models;

namespace GestionStages.Services;

public class UserService
{
    private readonly List<User> _users;

    public UserService()
    {
        _users =
        [
            new User
            {
                Id = 1,
                FullName = "Administrateur",
                Email = "admin@example.com",
                PasswordHash = HashPassword("Admin123!"),
                Role = UserRole.Admin,
                IsActive = true
            },
            new User
            {
                Id = 2,
                FullName = "Responsable RH",
                Email = "rh@example.com",
                PasswordHash = HashPassword("Rh123456!"),
                Role = UserRole.RH,
                IsActive = true
            },
            new User
            {
                Id = 3,
                FullName = "Encadrant",
                Email = "encadrant@example.com",
                PasswordHash = HashPassword("Encadrant123!"),
                Role = UserRole.Encadrant,
                IsActive = true
            }
        ];
    }

    public IReadOnlyList<User> GetAll()
    {
        return _users;
    }

    public User? GetById(int id)
    {
        return _users.FirstOrDefault(user => user.Id == id);
    }

    public User? GetByEmail(string email)
    {
        return _users.FirstOrDefault(user =>
            string.Equals(
                user.Email,
                email,
                StringComparison.OrdinalIgnoreCase
            )
        );
    }

    public int GetNextId()
    {
        return _users.Count == 0
            ? 1
            : _users.Max(user => user.Id) + 1;
    }

    public void Add(User user)
    {
        _users.Add(user);
    }

    public bool Delete(int id)
    {
        var user = GetById(id);

        if (user is null)
        {
            return false;
        }

        _users.Remove(user);

        return true;
    }

    public static string HashPassword(string password)
    {
        using var sha256 = SHA256.Create();

        var bytes = sha256.ComputeHash(
            Encoding.UTF8.GetBytes(password)
        );

        return Convert.ToBase64String(bytes);
    }
}