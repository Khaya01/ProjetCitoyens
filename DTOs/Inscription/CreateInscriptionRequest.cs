using System.ComponentModel.DataAnnotations;

namespace ProjetCitoyens.DTOs.Inscriptions;

public class CreateInscriptionRequest
{
    public int ActiviteId { get; set; }

    public ParticipantInscriptionDto Responsable { get; set; } = new();

    public List<ParticipantAdditionnelDto> ParticipantsAdditionnels
    {
        get;
        set;
    } = [];
}