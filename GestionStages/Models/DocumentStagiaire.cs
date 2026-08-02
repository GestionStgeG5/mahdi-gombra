namespace GestionStages.Models;

public class DocumentStagiaire
{
    public int Id { get; set; }

    public string Nom { get; set; } = string.Empty;

    public string Type { get; set; } = string.Empty;

    public string Url { get; set; } = string.Empty;

    public DateTime DateAjout { get; set; } = DateTime.UtcNow;
}