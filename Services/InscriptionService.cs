// Services/InscriptionService.cs
using Microsoft.EntityFrameworkCore;
using ProjetCitoyens.Data;
using ProjetCitoyens.Models;
using ProjetCitoyens.DTOs.Inscription;
namespace ProjetCitoyens.Services;

public class InscriptionService : IInscriptionService
{
    private readonly AppDbContext _db;
    private readonly SQLService _sqlService;
    public InscriptionService(AppDbContext db, SQLService sqlService) 
    {
        _db = db;
        _sqlService = sqlService;
    }

    public async Task<(bool Succes, string Message)> InscrireAsync(CreateInscriptionRequest inscriptionRequest, CancellationToken cancellationToken)
    {
        var responsable = inscriptionRequest.Responsable;

        if (string.IsNullOrWhiteSpace(responsable.Prenom) ||
            string.IsNullOrWhiteSpace(responsable.Nom) ||
            string.IsNullOrWhiteSpace(responsable.Email))
        {
            return (false, "Tous les champs du responsable sont obligatoires.");
        }

        var activite = await _db.Activites
            .Include(a => a.Inscriptions)
            .ThenInclude(i => i.IdCitoyenNavigation)
            .FirstOrDefaultAsync(
            a => a.Id == inscriptionRequest.ActiviteId,
            cancellationToken);

        if (activite is null)
            return (false, "Activité introuvable.");

        if (activite.Statut != StatutActivite.Ouverte)
            return (false, "Désolé, l'activité vient d'afficher complet.");

        if (activite.DateHeure <= DateTime.Now.AddHours(24))
            return (false, "Les inscriptions sont fermées pour cette activité.");
        //user already subbed
        var inscriptionExistante =
            await _sqlService.GetInscriptionByEmailAsync(
                activite.Id,
                responsable.Email,
                cancellationToken);

        var participantsAAjouter =
        inscriptionRequest.ParticipantsAdditionnels
            .Where(p =>
                !string.IsNullOrWhiteSpace(p.Prenom) &&
                !string.IsNullOrWhiteSpace(p.Nom))
            .Where(p =>
                !_sqlService.ParticipantExisteDeja(
                    activite,
                    p.Prenom,
                    p.Nom))
            .ToList();
        if (inscriptionExistante != null)
        {
            if (!participantsAAjouter.Any())
            {
                return (
                    false,
                    "Le responsable et tous les participants sont déjà inscrits."
                );
            }

            foreach (var participant in participantsAAjouter)
            {
                inscriptionExistante.ParticipantInscriptions.Add(
                    new ParticipantInscription
                    {
                        Prenom = participant.Prenom,
                        Nom = participant.Nom
                    });
            }

            await _db.SaveChangesAsync(cancellationToken);

            return (
                true,
                $"{participantsAAjouter.Count} participant(s) ajouté(s) à l'inscription existante."
            );
        }
        int nombreParticipants =
        inscriptionExistante == null
            ? 1 + participantsAAjouter.Count
            : participantsAAjouter.Count;

        int placesRestantes =
        activite.CapaciteMax -
        activite.Inscriptions.Count(i =>
        i.Statut == StatutInscription.Confirmee);

        if (placesRestantes < nombreParticipants)
        {
            if (placesRestantes <= 0)
            {
                activite.Statut = StatutActivite.Complete;
                await _db.SaveChangesAsync(cancellationToken);
            }

            return (false,
            $"Il ne reste que {placesRestantes} place(s) disponible(s).");
        }

        // Responsable
        var citoyen = await _db.Citoyens
            .FirstOrDefaultAsync(
                c => c.Courriel == responsable.Email,
                cancellationToken);

        if (citoyen is null)
        {
            citoyen = new Citoyen
            {
                Prenom = responsable.Prenom,
                Nom = responsable.Nom,
                Courriel = responsable.Email
            };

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

        foreach (var participant in inscriptionRequest.ParticipantsAdditionnels)
        {
            if (string.IsNullOrWhiteSpace(participant.Prenom) ||
                string.IsNullOrWhiteSpace(participant.Nom))
            {
                continue;
            }

            inscription.ParticipantInscriptions.Add(
                new ParticipantInscription
                {
                    Prenom = participant.Prenom,
                    Nom = participant.Nom
                });
        }

        try
        {
            if (placesRestantes == nombreParticipants)
                activite.Statut = StatutActivite.Complete;

            await _db.SaveChangesAsync(cancellationToken);

            return (true, "Inscription confirmée !");
        }
        catch (DbUpdateException)
        {
            return (false, "Désolé, l'activité vient d'afficher complet.");
        }
    }
}