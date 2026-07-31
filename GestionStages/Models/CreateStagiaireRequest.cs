using System.ComponentModel.DataAnnotations;

namespace GestionStages.Models;

public class CreateStagiaireRequest
{
    [Required]
    public int CandidatureId { get; set; }

    [Required]
    public string Departement { get; set; } = string.Empty;

    [Required]
    public string Encadrant { get; set; } = string.Empty;

    [Required]
    public DateTime DateDebut { get; set; }

    [Required]
    public DateTime DateFin { get; set; }
}