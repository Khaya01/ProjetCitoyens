using Microsoft.EntityFrameworkCore;
using ProjetCitoyens.Data;
using ProjetCitoyens.Models;
public class SQLService{

    private readonly AppDbContext _db;
    public SQLService(AppDbContext db)
    {
        _db = db ?? throw new ArgumentNullException(nameof(db));
    }

    // VÉRIFICATIONS D'EXISTENCE
    public Task<bool> ActivityNameExistsAsync(
        string activityName,
        CancellationToken cancellationToken = default)
    {
        return _db.Activites.AnyAsync(
            x => x.Titre == activityName,
            cancellationToken);
    }


    public Task<bool> PendingRequestNameExistsAsync(
        string activityName,
        CancellationToken cancellationToken = default)
    {
        return _db.ActivityRequests.AnyAsync(
            x =>
                x.ActivityName == activityName &&
                x.Status != ActivityRequestStatus.Rejected.ToString() && 
                x.Status != ActivityRequestStatus.Expired.ToString(),
            cancellationToken);
    }

    // RÉCUPÉRATION D'UNE ACTIVITÉ AVEC SES INSCRIPTIONS

    public async Task<Activite?> GetActiviteWithInscriptionsAsync(
        int activiteId,
        CancellationToken cancellationToken = default)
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

    // RECHERCHER UN CITOYEN PAR COURRIEL
    public async Task<Citoyen?> GetCitoyenByEmailAsync(
        string email,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return null;
        }

        string emailNormalise = email.Trim().ToLower();

        return await _db.Citoyens.FirstOrDefaultAsync(
            c => c.Courriel.ToLower() == emailNormalise,
            cancellationToken);
    }
    
    // RECHERCHER L'INSCRIPTION D'UN CITOYEN À UNE ACTIVITÉ
    public async Task<Inscription?> GetInscriptionByEmailAsync(
        int activiteId,
        string email,
        CancellationToken cancellationToken = default)
    {
        string emailNormalise = email.Trim().ToLower();

        return await _db.Inscriptions
            .Include(i => i.ParticipantInscriptions)
            .Include(i => i.IdCitoyenNavigation)
            .FirstOrDefaultAsync(
                i =>
                    i.IdActivite == activiteId &&
                    i.IdCitoyenNavigation != null &&
                    i.IdCitoyenNavigation.Courriel.ToLower() ==
                        emailNormalise, cancellationToken);
    }

    // VÉRIFIER SI UN PARTICIPANT ADDITIONNEL EXISTE DÉJÀ
    public bool ParticipantExisteDeja(
        Activite activite,
        string prenom,
        string nom)
    {
        return activite.Inscriptions
            .SelectMany(i => i.ParticipantInscriptions)
            .Any(p =>
                string.Equals(p.Prenom, prenom, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(p.Nom, nom, StringComparison.OrdinalIgnoreCase));
    }

    // CALCULER LES PLACES RESTANTES
    public int GetPlacesRestantes(Activite activite)
{
    var occupees = activite.Inscriptions
        .Where(i => i.Statut == StatutInscription.Confirmee.ToString())
        .Sum(i => 1 + i.ParticipantInscriptions.Count);

    return Math.Max(0, activite.CapaciteMax - occupees);
}

    // CALCULER COMBIEN DE PARTICIPANTS PEUVENT ENCORE ÊTRE AJOUTÉS
    public async Task<int> PeutAjouterParticipantAsync(
        int activiteId,
        int citoyenId,
        CancellationToken cancellationToken = default)
    {
        int nbParticipantsAdditionnels =
            await _db.ParticipantInscriptions
                .CountAsync(
                    pi =>
                        pi.IdInscriptionNavigation.IdActivite == activiteId &&
                        pi.IdInscriptionNavigation.IdCitoyen == citoyenId,
                    cancellationToken);

        /*Maximum = 4 personnes :
         * - 1 responsable, maximum 3 participants additionnels*/
         
        return Math.Max(
            0,
            3 - nbParticipantsAdditionnels);
    }
}