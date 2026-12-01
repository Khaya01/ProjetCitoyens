using ProjetCitoyens.Models;
using ProjetCitoyens.Data;
using Microsoft.EntityFrameworkCore;

using Microsoft.AspNetCore.Components.Forms;
using ProjetCitoyens.Services.Activities.ActivityCreation;
public class ActiviteService : IActiviteService
{
    private readonly AppDbContext _db;
    private readonly IActivityFileStorageService _fileStorage;

// Crud
    // Citoyents
    // Task<Activite?> GetActivitesOuvertesAsync(int id);
    // Task<Activite?> InscriptionActiviteAsync(int activiteId, int citoyenId);
    // // Admins
    // Task<Activite?> GetAllActiviteAsync();
    // Task<Activite?> AjouterActiviteAsync(Activite activite);
    // Task<Activite?> ModifierActiviteAsync(Activite activite);
    //Task<bool> SupprimerActiviteAsync(int id);
    //Task<List<Activite?>> GetListInscriptionActiviteAsync(int activiteId);
    //Task<Activite?> ExportDonneesCSVAsync();


// 
    public ActiviteService(
    AppDbContext db,
    IActivityFileStorageService fileStorage)
{
    _db = db;
    _fileStorage = fileStorage;
}

    public async Task<List<Activite?>> GetAllActiviteAsync()
    {
        return await _db.Activites
            .Include(a => a.Inscriptions)
                .ThenInclude(i => i.ParticipantInscriptions)
            .ToListAsync();
    }

    public async Task<List<Activite>?> GetActiviteOuverteAsync()
    {
        return await _db.Activites
            .Where(a => a.Statut == StatutActivite.Ouverte)
            .Include(a => a.Inscriptions)
                .ThenInclude(i => i.ParticipantInscriptions)
            .ToListAsync();
    }

    public async Task<Activite?> GetByIdAsync(int id)
    {
        return await _db.Activites
            .Include(a => a.Inscriptions)
                .ThenInclude(i => i.IdCitoyenNavigation)
            .Include(a => a.Inscriptions)
                .ThenInclude(i => i.ParticipantInscriptions)
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task<Activite> CreerAsync(Activite activite)
{
    activite.Statut = StatutActivite.Ouverte;

    _db.Activites.Add(activite);
    await _db.SaveChangesAsync();

    return activite;
}

public async Task<Activite> CreerAvecFichiersAsync(
    Activite activite,
    IBrowserFile mainImage,
    IReadOnlyList<IBrowserFile> additionalDocuments,
    CancellationToken cancellationToken = default)
{
    await using var transaction =
        await _db.Database.BeginTransactionAsync(cancellationToken);

    try
    {
        activite.Statut = StatutActivite.Ouverte.ToString();

        // 1. Insert the activity to obtain its ID.
        _db.Activites.Add(activite);
        await _db.SaveChangesAsync(cancellationToken);

        // 2. Save the physical files.
        var documents = await _fileStorage.SaveActivityFilesAsync(
            activite.Id,
            mainImage,
            additionalDocuments,
            cancellationToken);

        // 3. Assign the main image path to the activity.
        activite.Image = documents
            .Single(x => x.EstImagePrincipale)
            .CheminFichier;

        // 4. Save document metadata.
        _db.Set<DocumentActivite>().AddRange(documents);

        await _db.SaveChangesAsync(cancellationToken);

        // 5. Commit the database changes.
        await transaction.CommitAsync(cancellationToken);

        return activite;
    }
    catch
    {
        // Delete any physical files that were created.
        try
        {
            await _fileStorage.DeleteActivityFilesAsync(
                activite.Id,
                CancellationToken.None);
        }
        catch
        {
            // Preserve the original exception.
        }

        // The transaction is rolled back when disposed.
        throw;
    }
}

    // Inscription pour un citoyen
    public async Task<Activite?> InscriptionActiviteAsync(int activiteId, int
    citoyenId)
        {
            var activite = await _db.Activites
                .Include(a => a.Inscriptions)
                .FirstOrDefaultAsync(a => a.Id == activiteId);
    
            if (activite == null) return null;
    
            var citoyen = await _db.Citoyens.FindAsync(citoyenId);
            if (citoyen == null) return null;
    
            var inscription = new Inscription
            {
                IdActivite = activiteId,
                IdCitoyen = citoyenId,
                Statut = StatutInscription.EnAttente.ToString(),
            };
    
            _db.Inscriptions.Add(inscription);
            await _db.SaveChangesAsync();
    
            return activite;
        }


    // Calculer le nombre de places restantes pour une activité
    public int CalculerPlacesRestantes(Activite activite)
    {
        activite.Statut = StatutActivite.Ouverte;

        _db.Activites.Add(activite);
        await _db.SaveChangesAsync();

        return activite;
    }

    public async Task<Activite?> InscriptionActiviteAsync(
        int activiteId, int citoyenId)
    {
        var activite = await _db.Activites
            .Include(a => a.Inscriptions)
            .FirstOrDefaultAsync(a => a.Id == activiteId);

        if (activite == null) return null;

        var citoyen = await _db.Citoyens.FindAsync(citoyenId);
        if (citoyen == null) return null;

        var inscription = new Inscription
        {
            IdActivite = activiteId,
            IdCitoyen = citoyenId,
            Statut = StatutInscription.EnAttente.ToString(),
        };

        _db.Inscriptions.Add(inscription);
        await _db.SaveChangesAsync();

        return activite;
    }

    public int CalculerPlacesRestantes(Activite activite)
    {
        if (activite == null)
            throw new ArgumentNullException(nameof(activite));

        var statutConfirme = StatutInscription.Confirmee.ToString();

        var placesOccupees = activite.Inscriptions
            .Where(i => i.Statut == statutConfirme)
            .Sum(i => 1 + i.ParticipantInscriptions.Count);

        return Math.Max(0, activite.CapaciteMax - placesOccupees);
    }

    public async Task<Activite?> AjouterActiviteAsync(Activite activite)
    {
        if (activite == null)
            throw new ArgumentNullException(nameof(activite));

        _db.Activites.Add(activite);
        await _db.SaveChangesAsync();

        return activite;
    }

    public async Task<Activite?> ModifierActiviteAsync(Activite activite)
    {
        if (activite == null)
            throw new ArgumentNullException(nameof(activite));

        _db.Activites.Update(activite);
        await _db.SaveChangesAsync();

        return activite;
    }

    public async Task<bool> SupprimerActiviteAsync(int id)
    {
        var activite = await _db.Activites.FindAsync(id);
        if (activite == null) return false;

        _db.Activites.Remove(activite);
        await _db.SaveChangesAsync();

        return true;
    }

    public async Task<List<Citoyen>> GetListInscriptionActiviteAsync(int activiteId)
    {
        var activite = await _db.Activites
            .Include(a => a.Inscriptions)
                .ThenInclude(i => i.IdCitoyenNavigation)
            .FirstOrDefaultAsync(a => a.Id == activiteId);

        if (activite == null)
            return new List<Citoyen>();

        return activite.Inscriptions
            .Where(i => i.IdCitoyenNavigation != null)
            .Select(i => i.IdCitoyenNavigation!)
            .ToList();
    }

    public async Task<int> GetPlacesRestantesAsync(int activiteId)
    {
        var activite = await _db.Activites
            .FirstAsync(a => a.Id == activiteId);

        var nbResponsables = await _db.Inscriptions
            .CountAsync(i => i.IdActivite == activiteId);

        var nbParticipantsAdditionnels = await _db.ParticipantInscriptions
            .CountAsync(p => p.IdInscriptionNavigation.IdActivite == activiteId);

        var nbParticipantsTotal = nbResponsables + nbParticipantsAdditionnels;

        return Math.Max(0, activite.CapaciteMax - nbParticipantsTotal);
    }
}