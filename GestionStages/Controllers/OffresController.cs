using GestionStages.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GestionStages.Controllers;

[ApiController]
[Route("api/offres")]
public class OffresController : ControllerBase
{
    private static readonly List<Offre> Offres =
    [
        new Offre
        {
            Id = 1,
            Titre = "Stage développeur .NET",
            Departement = "Informatique",
            Technologie = ".NET C#",
            DatePublication = DateTime.Today.AddDays(-2),
            EstActive = true,
            EstArchivee = false
        },
        new Offre
        {
            Id = 2,
            Titre = "Stage développeur Vue.js",
            Departement = "Informatique",
            Technologie = "Vue.js TypeScript",
            DatePublication = DateTime.Today.AddDays(-4),
            EstActive = true,
            EstArchivee = false
        },
        new Offre
        {
            Id = 3,
            Titre = "Stage Data Analyst",
            Departement = "Data",
            Technologie = "Power BI SQL",
            DatePublication = DateTime.Today.AddDays(-6),
            EstActive = true,
            EstArchivee = false
        },
        new Offre
        {
            Id = 4,
            Titre = "Stage ingénieur Java",
            Departement = "Développement",
            Technologie = "Java Spring Boot",
            DatePublication = DateTime.Today.AddDays(-8),
            EstActive = true,
            EstArchivee = false
        },
        new Offre
        {
            Id = 5,
            Titre = "Ancienne offre React",
            Departement = "Informatique",
            Technologie = "React",
            DatePublication = DateTime.Today.AddMonths(-3),
            EstActive = false,
            EstArchivee = true
        }
    ];

    [HttpGet("publiees")]
    [AllowAnonymous]
    public IActionResult GetOffresPubliees(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 3,
        [FromQuery] string? search = null)
    {
        if (page < 1)
        {
            page = 1;
        }

        if (pageSize < 1 || pageSize > 50)
        {
            pageSize = 3;
        }

        var query = Offres
            .Where(offre =>
                offre.EstActive &&
                !offre.EstArchivee
            );

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(offre =>
                offre.Titre.Contains(
                    search,
                    StringComparison.OrdinalIgnoreCase
                )
                ||
                offre.Technologie.Contains(
                    search,
                    StringComparison.OrdinalIgnoreCase
                )
            );
        }

        var totalItems = query.Count();

        var totalPages = (int)Math.Ceiling(
            totalItems / (double)pageSize
        );

        var items = query
            .OrderByDescending(offre => offre.DatePublication)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(offre => new
            {
                offre.Id,
                offre.Titre,
                offre.Departement,
                offre.Technologie,
                offre.DatePublication
            })
            .ToList();

        return Ok(new
        {
            items,
            page,
            pageSize,
            totalItems,
            totalPages
        });
    }
}