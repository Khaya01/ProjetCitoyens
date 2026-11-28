using Microsoft.AspNetCore.Components.Forms;
using ProjetCitoyens.Models;

public interface IActiviteService
{
    Task<List<Activite?>> GetAllActiviteAsync();

    Task<List<Activite>?> GetActiviteOuverteAsync();

    Task<Activite?> GetByIdAsync(int id);
    Task<int> GetPlacesRestantesAsync(int activiteId);
    int CalculerPlacesRestantes(Activite activite);
    Task<Activite> CreerAsync(Activite activite);

// Crud
    // Citoyents

    Task<Activite?> InscriptionActiviteAsync(int activiteId, int citoyenId);
    // Admins

    Task<Activite?> AjouterActiviteAsync(Activite activite);
    Task<Activite?> ModifierActiviteAsync(Activite activite);
    Task<bool> SupprimerActiviteAsync(int id);
    Task<List<Citoyen>> GetListInscriptionActiviteAsync(int activiteId);
    //Task<Activite?> ExportDonneesExcelAsync();

    Task<Activite> CreerAvecFichiersAsync(
    Activite activite,
    IBrowserFile mainImage,
    IReadOnlyList<IBrowserFile> additionalDocuments,
    CancellationToken cancellationToken = default);

}