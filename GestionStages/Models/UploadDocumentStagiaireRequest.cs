using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace GestionStages.Models;

public class UploadDocumentStagiaireRequest
{
    [Required]
    public string Nom { get; set; } = string.Empty;

    [Required]
    public string Type { get; set; } = string.Empty;

    [Required]
    public IFormFile Fichier { get; set; } = null!;
}