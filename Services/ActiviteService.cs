using ProjetCitoyens.Models;
using ProjetCitoyens.Data;
using Microsoft.EntityFrameworkCore;

public class ActiviteService : IActiviteService
{
    private readonly AppDbContext _db;

    public ActiviteService(AppDbContext db) => _db = db;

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
            .Where(i => i.Statut == StatutInscription.Confirmee.ToString()
                    && i.IdCitoyenNavigation != null)
            .Select(i => i.IdCitoyenNavigation!)
            .ToList();
            }

    // public async Task<int> GetPlacesRestantesAsync(int activiteId)
    // {
    //     var activite = await _db.Activites
    //         .FirstAsync(a => a.Id == activiteId);

    //     var nbResponsables = await _db.Inscriptions
    //         .CountAsync(i => i.IdActivite == activiteId);

    //     var nbParticipantsAdditionnels = await _db.ParticipantInscriptions
    //         .CountAsync(p => p.IdInscriptionNavigation.IdActivite == activiteId);

    //     var nbParticipantsTotal = nbResponsables + nbParticipantsAdditionnels;

    //     return Math.Max(0, activite.CapaciteMax - nbParticipantsTotal);
    // }

    public async Task<int> GetPlacesRestantesAsync(int activiteId)
    {
        var activite = await GetByIdAsync(activiteId)
            ?? throw new InvalidOperationException("Activité introuvable.");

        return CalculerPlacesRestantes(activite);
    }
}