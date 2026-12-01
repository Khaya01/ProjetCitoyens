namespace ProjetCitoyens.Models;

public partial class ListeAttente
{
    public int Id { get; set; }
    public int IdActivite { get; set; }
    public string Prenom { get; set; } = null!;
    public string Nom { get; set; } = null!;
    public string Courriel { get; set; } = null!;
    public DateTime CreeLeUtc { get; set; } = DateTime.UtcNow;
    public virtual Activite IdActiviteNavigation { get; set; } = null!;
}