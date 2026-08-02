using System.ComponentModel.DataAnnotations;

namespace GestionStages.Models;

public class UpdateStagiaireAffectationRequest
{
    [Required]
    public string Departement { get; set; } = string.Empty;

    [Required]
    public int EncadrantId { get; set; }
}