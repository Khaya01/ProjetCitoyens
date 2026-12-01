using Microsoft.EntityFrameworkCore;
using ProjetCitoyens.Data;
using ProjetCitoyens.Models;
using ProjetCitoyens.Services.Email;
using System.Threading;

namespace ProjetCitoyens.Services.Activities;


public interface IListeAttenteService
{
    Task<(bool Success, string Message)> JoindreAsync(int idActivite, string prenom, string nom, string courriel);
    Task<List<ListeAttente>> ObtenirAsync(int idActivite);
    Task NotifierPlaceLibereeAsync(int idActivite);
}

public class ListeAttenteService : IListeAttenteService
{
    private readonly AppDbContext _db;
    private readonly IActiviteService _activites;
    private readonly IEmailSendingService _email;
    private readonly IConfiguration _config;
    private readonly ILogger<ListeAttenteService> _logger;

    public ListeAttenteService(AppDbContext db, IActiviteService activites,
        IEmailSendingService email, IConfiguration config, ILogger<ListeAttenteService> logger)
    {
        _db = db; _activites = activites; _email = email; _config = config; _logger = logger;
    }

    private static DateTime MaintenantQuebec() =>
    TimeZoneInfo.ConvertTimeBySystemTimeZoneId(DateTimeOffset.UtcNow, "America/Toronto").DateTime;

    private Task<Activite?> ChargerAsync(int id) =>
        _db.Activites
            .Include(a => a.Inscriptions).ThenInclude(i => i.ParticipantInscriptions)
            .Include(a => a.Inscriptions).ThenInclude(i => i.IdCitoyenNavigation)
            .FirstOrDefaultAsync(a => a.Id == id);

    public async Task<(bool Success, string Message)> JoindreAsync(
        int idActivite, string prenom, string nom, string courriel)
    {
        var activite = await ChargerAsync(idActivite);
        if (activite is null)
            return (false, "Activité introuvable.");

        if (activite.DateHeure <= MaintenantQuebec().AddHours(24))
            return (false, "Les inscriptions sont fermées (moins de 24 h avant le début).");

        if (_activites.CalculerPlacesRestantes(activite) > 0)
            return (false, "Il reste des places : inscrivez-vous directement.");

        courriel = courriel.Trim().ToLowerInvariant();

        var dejaInscrit = activite.Inscriptions.Any(i =>
            i.Statut == StatutInscription.Confirmee.ToString()
            && i.IdCitoyenNavigation?.Courriel?.ToLower() == courriel);
        if (dejaInscrit)
            return (false, "Vous êtes déjà inscrit à cette activité.");

        if (await _db.ListesAttente.AnyAsync(l => l.IdActivite == idActivite && l.Courriel == courriel))
            return (false, "Vous êtes déjà sur la liste d'attente.");

        _db.ListesAttente.Add(new ListeAttente
        {
            IdActivite = idActivite,
            Prenom = prenom.Trim(),
            Nom = nom.Trim(),
            Courriel = courriel
        });
        await _db.SaveChangesAsync();

        return (true, "Vous êtes sur la liste d'attente. Vous recevrez un courriel si une place se libère.");
    }

    public async Task<List<ListeAttente>> ObtenirAsync(int idActivite) =>
    await _db.ListesAttente
        .Where(l => l.IdActivite == idActivite)
        .OrderBy(l => l.CreeLeUtc)
        .ToListAsync();

    public async Task NotifierPlaceLibereeAsync(int idActivite)
    {

        var activite = await ChargerAsync(idActivite);
        if (activite is null) return;

        // Plus de notification à moins de 24 h, ni s'il n'y a pas de place
        if (activite.DateHeure <= MaintenantQuebec().AddHours(24)) return;
        if (_activites.CalculerPlacesRestantes(activite) <= 0) return;

        var attente = await _db.ListesAttente
            .Where(l => l.IdActivite == idActivite)
            .OrderBy(l => l.CreeLeUtc)
            .ToListAsync();

        var baseUrl = _config["App:BaseUrl"];   
        var lien = $"{baseUrl}/activites/details/{idActivite}";

        foreach (var l in attente)
        {
            try
            {
                await _email.SendActivityStatusAsync(
                    l.Courriel,
                    activite.Titre,
                    "Une place s'est libérée",
                    $"Bonne nouvelle {l.Prenom}, une place vient de se libérer pour « {activite.Titre} ». " +
                    $"Premier arrivé, premier servi : inscrivez-vous ici : {lien} " +
                    "(inscriptions possibles jusqu'à 24 h avant le début).",
                    CancellationToken.None
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Échec du courriel de liste d'attente {Id}", l.Id);
            }
        }
    }
}