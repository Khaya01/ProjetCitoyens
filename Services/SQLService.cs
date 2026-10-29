using Microsoft.EntityFrameworkCore;
using ProjetCitoyens.Data;
using ProjetCitoyens.Models;
public class SQLService{

    private readonly AppDbContext _db;
    public SQLService(AppDbContext db)
    {
        _db = db ?? throw new ArgumentNullException(nameof(db));
    }
    public Task<bool> ActivityNameExistsAsync( string activityName, CancellationToken cancellationToken = default)
    {
        return _db.Activites.AnyAsync(x => x.Titre == activityName, cancellationToken);
    }

    public Task<bool> PendingRequestNameExistsAsync(string activityName, CancellationToken cancellationToken = default)
    {
        return _db.ActivityRequests.AnyAsync(
            x => x.ActivityName == activityName &&
                 x.Status != ActivityRequestStatus.Rejected &&
                 x.Status != ActivityRequestStatus.Expired,
            cancellationToken);
    }

    public async Task<Activite?> GetActiviteWithInscriptionsAsync(int activiteId, CancellationToken cancellationToken)
    {
        return await _db.Activites
            .Include(a => a.Inscriptions)
                .ThenInclude(i => i.IdCitoyenNavigation)
            .Include(a => a.Inscriptions)
                .ThenInclude(i => i.ParticipantInscriptions)
            .FirstOrDefaultAsync(
                a => a.Id == activiteId,
                cancellationToken);
    }

    public async Task<Citoyen?> GetCitoyenByEmailAsync(string email, CancellationToken cancellationToken)
    {
        return await _db.Citoyens
            .FirstOrDefaultAsync(c => 
            c != null && c.Courriel.ToLower() == email.ToLower(),
                cancellationToken);
    }

    public async Task<Inscription?> GetInscriptionByEmailAsync(int activiteId, string email, CancellationToken cancellationToken)
    {
        return await _db.Inscriptions
            .Include(i => i.ParticipantInscriptions)
            .Include(i => i.IdCitoyenNavigation)
            .FirstOrDefaultAsync(i =>
                i.IdActivite == activiteId &&
                i.Statut == StatutInscription.Confirmee &&
                i.IdCitoyenNavigation != null &&
                i.IdCitoyenNavigation.Courriel.ToLower() == email.ToLower(),
                cancellationToken);
    }
    public bool ParticipantExisteDeja(Activite activite, string prenom, string nom)
    {
        return activite.Inscriptions
            .SelectMany(i => i.ParticipantInscriptions)
            .Any(p =>
                p.Prenom.Equals(prenom, StringComparison.OrdinalIgnoreCase) &&
                p.Nom.Equals(nom, StringComparison.OrdinalIgnoreCase));
    }
    public int GetPlacesRestantes(Activite activite)
    {
        return activite.CapaciteMax -
            activite.Inscriptions.Count(i =>
                    i.Statut == StatutInscription.Confirmee);
    }
    public async Task<int> PeutAjouterParticipantAsync(
        int activiteId,
        int citoyenId,
        CancellationToken cancellationToken = default)
    {
        var nbParticipants = await _db.ParticipantInscriptions
            .CountAsync(pi =>
                pi.IdInscriptionNavigation.IdActivite == activiteId &&
                pi.IdInscriptionNavigation.IdCitoyen == citoyenId,
                cancellationToken);

        return Math.Max(0, 4 - (nbParticipants + 1));
    }
}