using GestionStages.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using GestionStages.Enums;

namespace GestionStages.Controllers;

[ApiController]
[Route("api/stagiaires")]
[Authorize(Roles = "RH,Admin")]
public class StagiairesController : ControllerBase
{
    // Temporary applications for testing.
    private static readonly List<Candidature> Candidatures =
    [
        new Candidature
        {
            Id = 1,
            Nom = "Ben Ali",
            Prenom = "Sami",
            Email = "sami@example.com",
            Telephone = "20123456",
            Statut = "Acceptée",
            OffreId = 1
        },
        new Candidature
        {
            Id = 2,
            Nom = "Trabelsi",
            Prenom = "Amine",
            Email = "amine@example.com",
            Telephone = "22123456",
            Statut = "En attente",
            OffreId = 2
        }
    ];

    private static readonly List<Stagiaire> Stagiaires = [];

    private static readonly List<string> Departements =
[
    "Informatique",
    "Ressources Humaines",
    "Finance",
    "Marketing"
];

    private static readonly List<User> Utilisateurs =
    [
        new User
    {
        Id = 3,
        Email = "encadrant@example.com",
        PasswordHash = string.Empty,
        Role = UserRole.Encadrant,
        FullName = "Encadrant Technique"
    },
    new User
    {
        Id = 4,
        Email = "encadrant.java@example.com",
        PasswordHash = string.Empty,
        Role = UserRole.Encadrant,
        FullName = "Mohamed Ben Salah"
    }
    ];

    // Return the applications for testing the frontend.
    [HttpGet("candidatures")]
    public IActionResult GetCandidatures()
    {
        return Ok(Candidatures);
    }

    // Create a trainee from an accepted application.
    [HttpPost]
    public IActionResult CreateStagiaire(
        [FromBody] CreateStagiaireRequest request)
    {
        var candidature = Candidatures.FirstOrDefault(
            c => c.Id == request.CandidatureId
        );

        if (candidature is null)
        {
            return NotFound(new
            {
                message = "Candidature introuvable."
            });
        }

        if (candidature.Statut != "Acceptée")
        {
            return BadRequest(new
            {
                message =
                    "Seule une candidature acceptée peut devenir un stagiaire."
            });
        }

        if (request.DateFin <= request.DateDebut)
        {
            return BadRequest(new
            {
                message =
                    "La date de fin doit être postérieure à la date de début."
            });
        }

        var stagiaire = new Stagiaire
        {
            Id = Stagiaires.Count + 1,

            // Automatically copied
            Nom = candidature.Nom,
            Prenom = candidature.Prenom,
            Email = candidature.Email,
            Telephone = candidature.Telephone,

            // Entered by RH
            Departement = request.Departement,
            Encadrant = request.Encadrant,
            DateDebut = request.DateDebut,
            DateFin = request.DateFin,

            // Relations
            OffreId = candidature.OffreId,
            CandidatureId = candidature.Id
        };

        Stagiaires.Add(stagiaire);

        // Automatically change application status.
        candidature.Statut = "Stage en cours";

        return CreatedAtAction(
            nameof(GetStagiaire),
            new { id = stagiaire.Id },
            stagiaire
        );
    }

    [HttpGet("{id}")]
    public IActionResult GetStagiaire(int id)
    {
        var stagiaire = Stagiaires.FirstOrDefault(
            s => s.Id == id
        );

        if (stagiaire is null)
        {
            return NotFound();
        }

        return Ok(stagiaire);
    }
    [HttpGet("options/departements")]
    public IActionResult GetDepartements()
    {
        return Ok(Departements);
    }

    [HttpGet("options/encadrants")]
    public IActionResult GetEncadrants()
    {
        var encadrants = Utilisateurs
            .Where(u => u.Role == UserRole.Encadrant)
            .Select(u => new
            {
                u.Id,
                u.FullName,
                u.Email
            });

        return Ok(encadrants);
    }
    [HttpPut("{id}/affectation")]
    public IActionResult UpdateAffectation(
    int id,
    [FromBody] UpdateStagiaireAffectationRequest request)
    {
        var stagiaire = Stagiaires.FirstOrDefault(s => s.Id == id);

        if (stagiaire is null)
        {
            return NotFound(new
            {
                message = "Stagiaire introuvable."
            });
        }

        var departement = Departements.FirstOrDefault(d =>
            string.Equals(
                d,
                request.Departement,
                StringComparison.OrdinalIgnoreCase
            )
        );

        if (departement is null)
        {
            return BadRequest(new
            {
                message = "Le département sélectionné est invalide."
            });
        }

        var encadrant = Utilisateurs.FirstOrDefault(u =>
            u.Id == request.EncadrantId &&
            u.Role == UserRole.Encadrant
        );

        if (encadrant is null)
        {
            return BadRequest(new
            {
                message = "L'encadrant sélectionné est invalide."
            });
        }

        stagiaire.Departement = departement;
        stagiaire.EncadrantId = encadrant.Id;
        stagiaire.Encadrant = encadrant.FullName;

        return Ok(new
        {
            message = "Affectation mise à jour avec succès.",
            stagiaire
        });
    }
    [HttpPut("{id}/suivi")]
    public IActionResult UpdateSuivi(
    int id,
    [FromBody] UpdateStagiaireSuiviRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new
            {
                message = "Les informations du suivi sont invalides.",
                errors = ModelState
            });
        }

        var stagiaire = Stagiaires.FirstOrDefault(s => s.Id == id);

        if (stagiaire is null)
        {
            return NotFound(new
            {
                message = "Stagiaire introuvable."
            });
        }

        if (request.DateFin <= request.DateDebut)
        {
            return BadRequest(new
            {
                message = "La date de fin doit être postérieure à la date de début."
            });
        }

        string[] statutsValides =
        [
            "Stage en cours",
        "Stage terminé"
        ];

        var statut = statutsValides.FirstOrDefault(s =>
            string.Equals(
                s,
                request.Statut,
                StringComparison.OrdinalIgnoreCase
            )
        );

        if (statut is null)
        {
            return BadRequest(new
            {
                message = "Le statut sélectionné est invalide."
            });
        }

        stagiaire.DateDebut = request.DateDebut;
        stagiaire.DateFin = request.DateFin;
        stagiaire.NombreHeures = request.NombreHeures;
        stagiaire.Statut = statut;

        return Ok(new
        {
            message = "Suivi administratif mis à jour avec succès.",
            stagiaire
        });
    }
    [HttpPost("{id}/documents")]
    public IActionResult AddDocument(
    int id,
    [FromBody] AddDocumentStagiaireRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new
            {
                message = "Les informations du document sont invalides.",
                errors = ModelState
            });
        }

        var stagiaire = Stagiaires.FirstOrDefault(s => s.Id == id);

        if (stagiaire is null)
        {
            return NotFound(new
            {
                message = "Stagiaire introuvable."
            });
        }

        string[] typesValides =
        [
            "Convention",
        "Attestation",
        "Autre"
        ];

        var type = typesValides.FirstOrDefault(t =>
            string.Equals(
                t,
                request.Type,
                StringComparison.OrdinalIgnoreCase
            )
        );

        if (type is null)
        {
            return BadRequest(new
            {
                message = "Le type de document est invalide."
            });
        }

        var document = new DocumentStagiaire
        {
            Id = stagiaire.Documents.Count + 1,
            Nom = request.Nom.Trim(),
            Type = type,
            Url = request.Url.Trim(),
            DateAjout = DateTime.UtcNow
        };

        stagiaire.Documents.Add(document);

        return Ok(new
        {
            message = "Document ajouté avec succès.",
            document,
            documents = stagiaire.Documents
        });
    }
}