using System.ComponentModel.DataAnnotations;

namespace GestionStages.Models;

public class UpdateStagiaireSuiviRequest
{
    [Required]
    public DateTime DateDebut { get; set; }

    [Required]
    public DateTime DateFin { get; set; }

    [Range(1, 5000)]
    public int NombreHeures { get; set; }

    [Required]
    public string Statut { get; set; } = string.Empty;
}