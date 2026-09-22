using ProjetCitoyens.Models;

public interface IActiviteService
{
    Task<List<Activite?>> GetAllActiviteAsync();

    Task<List<Activite>?> GetActiviteOuverteAsync();

    Task<Activite?> GetByIdAsync(int id);

    Task<Activite> CreerAsync(Activite activite);

    int CalculerPlacesRestantes(Activite activite);
}