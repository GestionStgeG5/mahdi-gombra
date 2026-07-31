using GestionStages.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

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
}