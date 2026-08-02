using System.ComponentModel.DataAnnotations;

namespace GestionStages.Models;

public class AddDocumentStagiaireRequest
{
    [Required]
    public string Nom { get; set; } = string.Empty;

    [Required]
    public string Type { get; set; } = string.Empty;

    [Required]
    [Url]
    public string Url { get; set; } = string.Empty;
}