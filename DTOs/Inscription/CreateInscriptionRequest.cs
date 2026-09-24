using System.ComponentModel.DataAnnotations;
using ProjetCitoyens.DTOs.Inscription;
namespace ProjetCitoyens.DTOs.Inscription;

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