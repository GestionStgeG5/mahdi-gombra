namespace GestionStages.Models;

public class DocumentStagiaire
{
    public int Id { get; set; }

    // Display name
    public string Nom { get; set; } = string.Empty;

    // Convention / Attestation / Rapport
    public string Type { get; set; } = string.Empty;

    // Original uploaded filename
    public string NomFichierOriginal { get; set; } = string.Empty;

    // Unique filename stored on the server
    public string NomFichierStocke { get; set; } = string.Empty;

    // Example: application/pdf
    public string ContentType { get; set; } = string.Empty;

    // File size in bytes
    public long Taille { get; set; }

    // Download API URL
    public string Url { get; set; } = string.Empty;

    public DateTime DateAjout { get; set; } = DateTime.UtcNow;
}