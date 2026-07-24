namespace GestionStages.Models;

public class Offre
{
    public int Id { get; set; }

    public string Titre { get; set; } = string.Empty;

    public string Departement { get; set; } = string.Empty;

    public string Technologie { get; set; } = string.Empty;

    public DateTime DatePublication { get; set; }

    public bool EstActive { get; set; }

    public bool EstArchivee { get; set; }
}