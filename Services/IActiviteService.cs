using ProjetCitoyens.Models;

public interface IActiviteService
{

    Task<Activite?> GetByIdAsync(int id);
    int CalculerPlacesRestantes(Activite activite);
}