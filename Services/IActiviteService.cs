using ProjetCitoyens.Models;

public interface IActiviteService
{

    Task<Activite?> GetByIdAsync(int id);
    int CalculerPlacesRestantes(Activite activite);

// Crud
    // Citoyents
    Task<Activite?> GetActiviteOuverteAsync(int id);
    Task<Activite?> InscriptionActiviteAsync(int activiteId, int citoyenId);
    // Admins
    Task<Activite?> GetAllActiviteAsync();
    Task<Activite?> GetActiviteOuverteAsync(int id);
    Task<Activite?> AjouterActiviteAsync(Activite activite);
    Task<Activite?> ModifierActiviteAsync(Activite activite);
    Task<bool> SupprimerActiviteAsync(int id);
    Task<List<Activite?>> GetListInscriptionActiviteAsync(int activiteId);
    Task<Activite?> ExportDonneesExcelAsync();

}