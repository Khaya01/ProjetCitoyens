namespace ProjetCitoyens.Services.Activities.ServicesInscription;

using System.Collections.Generic;
using ProjetCitoyens.Services.Activities.DTOs.InscriptionDTOs;
public class CreateInscriptionRequest
{
    public int ActiviteId { get; set; }

    public ParticipantInscriptionDto Responsable { get; set; } = new();

    public List<ParticipantAdditionnelDto> ParticipantsAdditionnels { get; set; }
            = new List<ParticipantAdditionnelDto>();

    public List<ParticipantInscriptionDto> Participants
    {
        get
        {
            var participants = new List<ParticipantInscriptionDto>
            {
                Responsable
            };

            participants.AddRange(
            ParticipantsAdditionnels.Select(p => new ParticipantInscriptionDto
            {
                Prenom = p.Prenom,
                Nom = p.Nom
            }));

            return participants;
        }
}
}
