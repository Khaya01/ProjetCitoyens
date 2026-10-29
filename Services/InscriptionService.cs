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
        Activite? activite = await _sqlService.GetActiviteWithInscriptionsAsync(inscriptionRequest.ActiviteId, cancellationToken);

        var participantsDemandes = inscriptionRequest.ParticipantsAdditionnels ?? [];
        if (activite is null)
            return (false, "Activité introuvable.");
    
        if (activite.Statut != StatutActivite.Ouverte)
            return (false, "Désolé, l'activité n'est plus ouverte.");

        if (activite.DateHeure <= DateTime.Now.AddHours(24))
            return (false, "Les inscriptions sont fermées pour cette activité.");

        //Citoyen avec l'email qui recevra la confirmation
        var citoyenResponsable = new Citoyen
        {
            Prenom = inscriptionRequest.Responsable.Prenom?.Trim() ?? string.Empty,
            Nom = inscriptionRequest.Responsable.Nom?.Trim() ?? string.Empty,
            Courriel = inscriptionRequest.Responsable.Email?.Trim() ?? string.Empty
        };
        //Vérifie si erreur dans le responsable
        if (string.IsNullOrWhiteSpace(citoyenResponsable.Prenom) ||
            string.IsNullOrWhiteSpace(citoyenResponsable.Nom) ||
            string.IsNullOrWhiteSpace(citoyenResponsable.Courriel))
        {
            return (false, "Tous les champs du responsable sont obligatoires.");
        }

        //Vérifie si erreur dans les participant additionnels
        var participantsAdditionnelsInvalide =
            participantsDemandes.Any(p =>
                string.IsNullOrWhiteSpace(p.Prenom) ||
                string.IsNullOrWhiteSpace(p.Nom));

        if (participantsAdditionnelsInvalide)
        {
            return (false, "Le prénom et le nom sont obligatoires pour chaque participant.");
        }

        //Vérifie si le responsable existe déjà
        var citoyen = await _db.Citoyens
            .FirstOrDefaultAsync(
                c => c.Courriel == citoyenResponsable.Courriel,
                cancellationToken);

        bool citoyenEstNouveau = citoyen is null;
        //Si exite pas, crée et save la db
        if (citoyenEstNouveau)
        {
            citoyen = citoyenResponsable;
            _db.Citoyens.Add(citoyen);
        }

        //Vérifie si le citoyen est déja inscrit
        Inscription? inscriptionExistante = null;
        if (!citoyenEstNouveau)
        {
            inscriptionExistante =
                await _sqlService.GetInscriptionByEmailAsync(
                    activite.Id,
                    citoyen.Courriel,
                    cancellationToken);
        }

        //Vérifie si un participant additionnel est déja inscrit : oui = ignored
        var participantsAAjouter =
            participantsDemandes
                .Where(p =>
                    !_sqlService.ParticipantExisteDeja(
                        activite,
                        p.Prenom,
                        p.Nom))
                .ToList();

        //Vérifie qu'il y as assez de places dans l'activité
        int nombrePlacesNecessaires = participantsAAjouter.Count + (inscriptionExistante is null ? 1 : 0);

        int nombrePlacesRestantes = _sqlService.GetPlacesRestantes(activite);

        if (nombrePlacesRestantes < nombrePlacesNecessaires)
        {
            return (false, $"Il ne reste que {nombrePlacesRestantes} place(s), " +
                    $"mais cette inscription en nécessite {nombrePlacesNecessaires}."
            );
        }

        //max de 3 personnes additionnelles par responsable / email
        if (inscriptionExistante is not null)
        {   
            int limiteParticipantAdd = await _sqlService.PeutAjouterParticipantAsync(activite.Id, citoyen.Id, cancellationToken);
            if(participantsAAjouter.Count > limiteParticipantAdd)
            {
                return (false, $"Maximum de 4 inscriptions total par Email. Vous pouvez ajouter {limiteParticipantAdd} personne(s) supplémentaire(s) à votre inscription");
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

            return (true, $"{participantsAAjouter.Count} participant(s) ajouté(s) à l'inscription existante.");
        }

        var inscription = new Inscription
        {
            IdActiviteNavigation = activite,
            IdCitoyenNavigation = citoyen,
            DateInscription = DateTime.Now,
            Statut = StatutInscription.EnAttente
        };

        _db.Inscriptions.Add(inscription);

        foreach (var participant in participantsAAjouter)
        {
            inscription.ParticipantInscriptions.Add(
                new ParticipantInscription
                {
                    Prenom = participant.Prenom.Trim(),
                    Nom = participant.Nom.Trim()
                });
        }

        try
        {
            if (nombrePlacesNecessaires == nombrePlacesRestantes)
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