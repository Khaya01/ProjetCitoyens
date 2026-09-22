using ProjetCitoyens.Models;

public interface IActiviteService
{

    Task<Activite?> GetByIdAsync(int id);
    int CalculerPlacesRestantes(Activite activite);
    Task<Activite> CreerAsync(Activite activite);

// Crud
    // Citoyents
    Task<List<Activite>?> GetActiviteOuverteAsync();
    Task<Activite?> InscriptionActiviteAsync(int activiteId, int citoyenId);
    // Admins
    Task<List<Activite?>> GetAllActiviteAsync();
    Task<Activite?> AjouterActiviteAsync(Activite activite);
    Task<Activite?> ModifierActiviteAsync(Activite activite);
    Task<bool> SupprimerActiviteAsync(int id);
    Task<List<Citoyen>> GetListInscriptionActiviteAsync(int activiteId);
    //Task<Activite?> ExportDonneesExcelAsync();

}