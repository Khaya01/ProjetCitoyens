// Services/InscriptionService.cs
using Microsoft.EntityFrameworkCore;
using ProjetCitoyens.Data;
using ProjetCitoyens.Models;

namespace ProjetCitoyens.Services;

public class InscriptionService : IInscriptionService
{
    private readonly AppDbContext _db;

    public InscriptionService(AppDbContext db) => _db = db;

    public async Task<(bool Succes, string Message)> InscrireAsync(int activiteId, string prenom, string nom, string courriel)
    {
        // Validation de base
        if (string.IsNullOrWhiteSpace(prenom) || string.IsNullOrWhiteSpace(nom) || string.IsNullOrWhiteSpace(courriel))
            return (false, "Tous les champs sont obligatoires.");

        if (!courriel.Contains('@') || !courriel.Contains('.'))
            return (false, "Le format du courriel est invalide.");

        // On recharge l'activité + ses inscriptions à chaque tentative (données fraîches)
        var activite = await _db.Activites
            .Include(a => a.Inscriptions)
            .FirstOrDefaultAsync(a => a.Id == activiteId);

        if (activite is null)
            return (false, "Activité introuvable.");

        if (activite.Statut != StatutActivite.Ouverte)
            return (false, "Désolé, l'activité vient d'afficher complet.");

        // Fermeture 24h avant (RA-DEL-01)
        if (activite.DateHeure <= DateTime.Now.AddHours(24))
            return (false, "Les inscriptions sont fermées pour cette activité.");

        // Unicité courriel + activité (RA-VAL-03)
        bool dejaInscrit = activite.Inscriptions.Any(i =>
            i.Statut == StatutInscription.Confirmee &&
            i.IdCitoyenNavigation != null &&
            i.IdCitoyenNavigation.Courriel.Equals(courriel, StringComparison.OrdinalIgnoreCase));

        if (dejaInscrit)
            return (false, "Ce courriel est déjà inscrit à cette activité.");

        int placesRestantes = activite.CapaciteMax - activite.Inscriptions.Count(i => i.Statut == StatutInscription.Confirmee);
        if (placesRestantes <= 0)
        {
            activite.Statut = StatutActivite.Complete;
            await _db.SaveChangesAsync();
            return (false, "Désolé, l'activité vient d'afficher complet.");
        }

        // Citoyen existant ou nouveau
        var citoyen = await _db.Citoyens.FirstOrDefaultAsync(c => c.Courriel.Equals(courriel, StringComparison.OrdinalIgnoreCase));
        if (citoyen is null)
        {
            citoyen = new Citoyen { Prenom = prenom, Nom = nom, Courriel = courriel };
            _db.Citoyens.Add(citoyen);
        }

        var inscription = new Inscription
        {
            IdActiviteNavigation = activite,
            IdCitoyenNavigation = citoyen,
            DateInscription = DateTime.Now,
            Statut = StatutInscription.Confirmee
        };
        _db.Inscriptions.Add(inscription);

        // Race condition : concurrency check avant de sauvegarder
        try
        {
            if (activite.CapaciteMax - (activite.Inscriptions.Count(i => i.Statut == StatutInscription.Confirmee) + 1) == 0)
                activite.Statut = StatutActivite.Complete;

            await _db.SaveChangesAsync();
            return (true, "Inscription confirmée !");
        }
        catch (DbUpdateException)
        {
            return (false, "Désolé, l'activité vient d'afficher complet.");
        }
    }
}