namespace GestionStages.Models;

public class Candidature
{
    public int Id { get; set; }

    public string Nom { get; set; } = string.Empty;

    public string Prenom { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Telephone { get; set; } = string.Empty;

    public string Statut { get; set; } = string.Empty;

    public int OffreId { get; set; }

    public DateTime DateSoumission { get; set; } =
        DateTime.UtcNow;
}