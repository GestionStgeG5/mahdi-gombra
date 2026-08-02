namespace GestionStages.Models;

public class Stagiaire
{
    public int Id { get; set; }

    public string Nom { get; set; } = string.Empty;

    public string Prenom { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Telephone { get; set; } = string.Empty;

    public string Departement { get; set; } = string.Empty;

    public string Encadrant { get; set; } = string.Empty;

    public int? EncadrantId { get; set; }

    public DateTime DateDebut { get; set; }

    public DateTime DateFin { get; set; }

    public int OffreId { get; set; }

    public int CandidatureId { get; set; }

    public int NombreHeures { get; set; }

    public string Statut { get; set; } = "Stage en cours";

    public List<DocumentStagiaire> Documents { get; set; } = [];
}