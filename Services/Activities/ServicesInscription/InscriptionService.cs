// Services/InscriptionService.cs
using Microsoft.EntityFrameworkCore;
using ProjetCitoyens.Data;
using ProjetCitoyens.Models;
using ProjetCitoyens.Services.Activities.DTOs.InscriptionDTOs;
using ProjetCitoyens.Services.Email;
using ProjetCitoyens.Services.Email.Tokens;

namespace ProjetCitoyens.Services.Activities.ServicesInscription;

public class InscriptionService : IInscriptionService
{
    private readonly AppDbContext _db;
    private readonly SQLService _sqlService;
    private readonly IEmailSendingService _emailSender;
    private readonly IInscriptionVerificationTokenService _inscriptionTokenService;
    public InscriptionService(
    AppDbContext db,
    SQLService sqlService,
    IEmailSendingService emailSender,
    IInscriptionVerificationTokenService inscriptionTokenService)
    {
        _db = db;
        _sqlService = sqlService;
        _emailSender = emailSender;
        _inscriptionTokenService = inscriptionTokenService;
    }

    /// <summary>
    /// Inscrit un responsable et ses participants additionnels à une activité.
    /// </summary>
    public async Task<(bool Succes, string Message)> InscrireAsync(CreateInscriptionRequest inscriptionRequest, CancellationToken cancellationToken)
    {
        // 1. RÉCUPÉRER L'ACTIVITÉ

        Activite? activite = await _sqlService.GetActiviteWithInscriptionsAsync(inscriptionRequest.ActiviteId, cancellationToken);
        if (activite is null)
        {
            return (false, "Activité introuvable.");
        }

        // 2. VÉRIFIER SI L'ACTIVITÉ ACCEPTE ENCORE DES INSCRIPTIONS

        if (activite.Statut != StatutActivite.Ouverte)
        {
            return (false, "Désolé, l'activité n'est plus ouverte.");
        }

        // Les inscriptions ferment 24 heures avant l'activité.
        if (activite.DateHeure <= DateTime.Now.AddHours(24))
        {
            return (false, "Les inscriptions sont fermées pour cette activité.");
        }

        // 3. NETTOYER ET VALIDER LES INFORMATIONS DU RESPONSABLE

        var responsable = inscriptionRequest.Responsable;

        if (responsable is null ||
            string.IsNullOrWhiteSpace(responsable.Prenom) ||
            string.IsNullOrWhiteSpace(responsable.Nom) ||
            string.IsNullOrWhiteSpace(responsable.Email))
        {
            return (
                false,
                "Tous les champs du responsable sont obligatoires."
            );
        }

        string prenomResponsable = responsable.Prenom.Trim();
        string nomResponsable = responsable.Nom.Trim();
        string emailResponsable = responsable.Email.Trim();

        // 4. NETTOYER LES PARTICIPANTS ADDITIONNELS

        var participantsDemandes = inscriptionRequest.ParticipantsAdditionnels ?? [];
    
        // On conserve uniquement les participants qui ont un prénom ET un nom.
        var participantsValides = participantsDemandes
            .Where(p =>
                !string.IsNullOrWhiteSpace(p.Prenom) &&
                !string.IsNullOrWhiteSpace(p.Nom))
            .Select(p => new ParticipantAdditionnelDto
            {
                Prenom = p.Prenom.Trim(),
                Nom = p.Nom.Trim()
            })
            .ToList();

        // 5. LIMITER À 4 PERSONNES AU TOTAL
        //    1 responsable + maximum 3 participants additionnels
        if (participantsValides.Count > 3)
        {
            return (
                false,
                "Un maximum de 4 personnes peut être inscrit avec le même courriel."
            );
        }

        // 6. RECHERCHER LE CITOYEN AVEC SON COURRIEL

        var citoyen = await _sqlService.GetCitoyenByEmailAsync(
            emailResponsable,
            cancellationToken);

        bool citoyenEstNouveau = citoyen is null;

        // 7. CRÉER LE CITOYEN SI IL N'EXISTE PAS

        if (citoyenEstNouveau)
        {
            citoyen = new Citoyen
            {
                Prenom = prenomResponsable,
                Nom = nomResponsable,
                Courriel = emailResponsable
            };

            // EF Core commence à suivre le nouveau citoyen.
            _db.Citoyens.Add(citoyen);
        }


        // À partir d'ici, citoyen ne devrait jamais être null.
        if (citoyen is null)
        {
            return (false, "Impossible de récupérer le citoyen.");
        }

        // 8. VÉRIFIER SI CE CITOYEN A DÉJÀ UNE INSCRIPTION
        //    POUR CETTE ACTIVITÉ

        var inscriptionExistante =
            await _sqlService.GetInscriptionByEmailAsync(
                activite.Id,
                emailResponsable,
                cancellationToken);

        // 9. RETIRER LES PARTICIPANTS DÉJÀ INSCRITS

        var participantsAAjouter = participantsValides
            .Where(p =>
                !_sqlService.ParticipantExisteDeja(
                    activite,
                    p.Prenom,
                    p.Nom))
            .ToList();

        // 10. CALCULER LES PLACES NÉCESSAIRES

        // Si le responsable possède déjà une inscription,
        // seule l'ajout des participants supplémentaires prend des places.
        int nombrePlacesNecessaires =
            participantsAAjouter.Count +
            (inscriptionExistante is null ? 1 : 0);

        int nombrePlacesRestantes =
            _sqlService.GetPlacesRestantes(activite);

        if (nombrePlacesRestantes < nombrePlacesNecessaires)
        {
            return (
                false,
                $"Il ne reste que {nombrePlacesRestantes} place(s), " +
                $"mais cette inscription en nécessite {nombrePlacesNecessaires}."
            );
        }

        // 11. SI UNE INSCRIPTION EXISTE DÉJÀ

        if (inscriptionExistante is not null)
        {
            int limiteParticipantAdd =
                await _sqlService.PeutAjouterParticipantAsync(
                    activite.Id,
                    citoyen.Id,
                    cancellationToken);

            if (participantsAAjouter.Count > limiteParticipantAdd)
            {
                return (
                    false,
                    $"Maximum de 4 inscriptions total par courriel. " +
                    $"Vous pouvez ajouter {limiteParticipantAdd} personne(s) supplémentaire(s)."
                );
            }

            // Ajouter les nouveaux participants à l'inscription existante.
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

        // 12. CRÉER UNE NOUVELLE INSCRIPTION

        var inscription = new Inscription
        {
            IdActivite = activite.Id,
            IdCitoyenNavigation = citoyen,
            DateInscription = DateTime.Now,
            Statut = StatutInscription.EnAttente.ToString()
        };

        _db.Inscriptions.Add(inscription);

        // 13. AJOUTER LES PARTICIPANTS ADDITIONNELS

        foreach (var participant in participantsAAjouter)
        {
            inscription.ParticipantInscriptions.Add(
                new ParticipantInscription
                {
                    Prenom = participant.Prenom,
                    Nom = participant.Nom
                });
        }

        // 14. SAUVEGARDER LES MODIFICATIONS

        try
        {
            // Si toutes les places sont maintenant utilisées,
            // l'activité devient complète.
            if (nombrePlacesNecessaires == nombrePlacesRestantes)
            {
                Console.WriteLine("!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!Toutes les places sont maintenant utilisées. L'activité devient complète.");
                activite.Statut = StatutActivite.Complete;
            }
            
            await _db.SaveChangesAsync(cancellationToken);
            var verificationUrl = _inscriptionTokenService.CreateVerificationUrl(
                inscription.Id,
                emailResponsable
            );
            await _emailSender.SendInscriptionVerificationAsync(
                emailResponsable,
                prenomResponsable,
                activite.Titre,
                verificationUrl,
                cancellationToken
            );
            return (true, "Un courriel de confirmation as été envoyé au responsable !");
        }
        catch (DbUpdateException ex)
        {
            Console.WriteLine("===== DB UPDATE EXCEPTION =====");
            Console.WriteLine(ex.Message);
            Console.WriteLine(ex.InnerException?.Message);
            Console.WriteLine(ex.ToString());

            return (
                false,
                "Erreur lors de l'inscription dans la base de données."
            );
        }
    }

    public async Task<bool> VerifyInscription(string token)
{
    // 1. Validate token signature and expiration
    if (!_inscriptionTokenService.TryValidateToken(token, out var payload))
    {
        Console.WriteLine("[VERIFY] Token invalid, expired, or signature mismatch.");
        return false;
    }

    Console.WriteLine($"[VERIFY] Token valid. Inscription ID: {payload!.InscriptionId}");
    Console.WriteLine($"[VERIFY] Token email: {payload.Email}");

    // 2. Load inscription AND its citizen
    var inscription = await _db.Inscriptions
        .Include(i => i.IdCitoyenNavigation)
        .FirstOrDefaultAsync(i => i.Id == payload.InscriptionId);

    if (inscription == null)
    {
        Console.WriteLine("[VERIFY] Inscription not found.");
        return false;
    }

    Console.WriteLine($"[VERIFY] Inscription found. Status: {inscription.Statut}");

    // 3. Check current status
    if (inscription.Statut != StatutInscription.EnAttente.ToString())
    {
        Console.WriteLine("[VERIFY] Inscription is not pending.");
        return false;
    }

    // 4. Check citizen navigation
    if (inscription.IdCitoyenNavigation == null)
    {
        Console.WriteLine("[VERIFY] Citizen navigation is null.");
        return false;
    }

    // 5. Compare emails
    if (!string.Equals(
        inscription.IdCitoyenNavigation.Courriel,
        payload.Email,
        StringComparison.OrdinalIgnoreCase))
    {
        Console.WriteLine("[VERIFY] Email mismatch.");
        Console.WriteLine($"[VERIFY] Database email: {inscription.IdCitoyenNavigation.Courriel}");
        Console.WriteLine($"[VERIFY] Token email: {payload.Email}");
        return false;
    }

    // 6. Confirm inscription
    inscription.Statut = StatutInscription.Confirmee.ToString();

    await _db.SaveChangesAsync();

    Console.WriteLine("[VERIFY] Inscription successfully confirmed.");

    return true;
}
}