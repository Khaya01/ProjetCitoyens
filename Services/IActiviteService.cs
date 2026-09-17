using ProjetCitoyens.Models;

public interface IActiviteService
{
    Task<List<Activite>> GetActivitesOuvertesAsync();
    Task<Activite?> GetByIdAsync(int id);
    // Task<Activite?> GetByNomAsync(string nom);
    int CalculerPlacesRestantes(Activite activite);
    Task<Activite> CreerAsync(Activite activite);
}