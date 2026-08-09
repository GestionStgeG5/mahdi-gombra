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
    private readonly IWebHostEnvironment _environment;

    public StagiairesController(
        IWebHostEnvironment environment
    )
    {
        _environment = environment;
    }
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
        OffreId = 1,
        DateSoumission = new DateTime(2026, 7, 20)
    },

    new Candidature
    {
        Id = 2,
        Nom = "Trabelsi",
        Prenom = "Amine",
        Email = "amine@example.com",
        Telephone = "22123456",
        Statut = "En attente",
        OffreId = 2,
        DateSoumission = new DateTime(2026, 8, 3)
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
    [HttpGet("dashboard/statistiques")]
    public IActionResult GetDashboardStatistiques()
    {
        var candidaturesParStatut = Candidatures
            .GroupBy(c => c.Statut)
            .Select(group => new
            {
                statut = group.Key,
                total = group.Count()
            })
            .OrderByDescending(item => item.total)
            .ToList();

        var stagiairesParDepartement = Stagiaires
            .Where(s =>
                !string.IsNullOrWhiteSpace(
                    s.Departement
                )
            )
            .GroupBy(s => s.Departement)
            .Select(group => new
            {
                departement = group.Key,
                total = group.Count()
            })
            .OrderByDescending(item => item.total)
            .ToList();

        var tendanceHebdomadaire = Candidatures
            .GroupBy(c =>
            {
                var date = c.DateSoumission.Date;

                var difference =
                    (7 +
                     (date.DayOfWeek - DayOfWeek.Monday))
                    % 7;

                return date.AddDays(-difference);
            })
            .OrderBy(group => group.Key)
            .Select(group => new
            {
                semaine =
                    group.Key.ToString("dd/MM/yyyy"),

                total = group.Count()
            })
            .ToList();

        return Ok(new
        {
            totalCandidatures =
                Candidatures.Count,

            totalStagiaires =
                Stagiaires.Count,

            candidaturesParStatut,

            stagiairesParDepartement,

            tendanceHebdomadaire
        });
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
    public async Task<IActionResult> UploadDocument(
     int id,
     [FromForm] UploadDocumentStagiaireRequest request
 )
    {
        var stagiaire = Stagiaires.FirstOrDefault(
            s => s.Id == id
        );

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
        "Rapport"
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

        if (
            request.Fichier is null ||
            request.Fichier.Length == 0
        )
        {
            return BadRequest(new
            {
                message = "Aucun fichier sélectionné."
            });
        }

        var extension = Path
            .GetExtension(request.Fichier.FileName)
            .ToLowerInvariant();

        string[] extensionsAutorisees =
        [
            ".pdf",
        ".doc",
        ".docx"
        ];

        if (!extensionsAutorisees.Contains(extension))
        {
            return BadRequest(new
            {
                message =
                    "Seuls les fichiers PDF et Word sont autorisés."
            });
        }

        const long tailleMax = 10 * 1024 * 1024;

        if (request.Fichier.Length > tailleMax)
        {
            return BadRequest(new
            {
                message =
                    "Le fichier ne doit pas dépasser 10 Mo."
            });
        }

        var dossier = Path.Combine(
            _environment.ContentRootPath,
            "Uploads",
            "Stagiaires",
            id.ToString()
        );

        Directory.CreateDirectory(dossier);

        var nomFichierStocke =
            $"{Guid.NewGuid()}{extension}";

        var cheminFichier = Path.Combine(
            dossier,
            nomFichierStocke
        );

        await using (
            var stream = new FileStream(
                cheminFichier,
                FileMode.Create
            )
        )
        {
            await request.Fichier.CopyToAsync(stream);
        }

        var documentId =
            stagiaire.Documents.Count == 0
                ? 1
                : stagiaire.Documents.Max(d => d.Id) + 1;

        var document = new DocumentStagiaire
        {
            Id = documentId,

            Nom = request.Nom.Trim(),

            Type = type,

            NomFichierOriginal =
                request.Fichier.FileName,

            NomFichierStocke =
                nomFichierStocke,

            ContentType =
                request.Fichier.ContentType,

            Taille =
                request.Fichier.Length,

            Url =
                $"/api/stagiaires/{id}/documents/{documentId}/download",

            DateAjout =
                DateTime.UtcNow
        };

        stagiaire.Documents.Add(document);

        return Ok(new
        {
            message = "Document ajouté avec succès.",
            document,
            documents = stagiaire.Documents
        });
    }
    [HttpGet("{id}/documents/{documentId}/download")]
    public IActionResult DownloadDocument(
    int id,
    int documentId
)
    {
        var stagiaire = Stagiaires.FirstOrDefault(
            s => s.Id == id
        );

        if (stagiaire is null)
        {
            return NotFound(new
            {
                message = "Stagiaire introuvable."
            });
        }

        var document = stagiaire.Documents.FirstOrDefault(
            d => d.Id == documentId
        );

        if (document is null)
        {
            return NotFound(new
            {
                message = "Document introuvable."
            });
        }

        var cheminFichier = Path.Combine(
            _environment.ContentRootPath,
            "Uploads",
            "Stagiaires",
            id.ToString(),
            document.NomFichierStocke
        );

        if (!System.IO.File.Exists(cheminFichier))
        {
            return NotFound(new
            {
                message = "Le fichier physique est introuvable."
            });
        }

        return PhysicalFile(
            cheminFichier,
            string.IsNullOrWhiteSpace(document.ContentType)
                ? "application/octet-stream"
                : document.ContentType,
            document.NomFichierOriginal
        );
    }


    [HttpDelete("{id}/documents/{documentId}")]
    public IActionResult DeleteDocument(
        int id,
        int documentId
    )
    {
        var stagiaire = Stagiaires.FirstOrDefault(
            s => s.Id == id
        );

        if (stagiaire is null)
        {
            return NotFound(new
            {
                message = "Stagiaire introuvable."
            });
        }

        var document = stagiaire.Documents.FirstOrDefault(
            d => d.Id == documentId
        );

        if (document is null)
        {
            return NotFound(new
            {
                message = "Document introuvable."
            });
        }

        var cheminFichier = Path.Combine(
            _environment.ContentRootPath,
            "Uploads",
            "Stagiaires",
            id.ToString(),
            document.NomFichierStocke
        );

        if (System.IO.File.Exists(cheminFichier))
        {
            System.IO.File.Delete(cheminFichier);
        }

        stagiaire.Documents.Remove(document);

        return Ok(new
        {
            message = "Document supprimé avec succès.",
            documents = stagiaire.Documents
        });
    }
}