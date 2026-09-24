using System.ComponentModel.DataAnnotations;

namespace ProjetCitoyens.DTOs.Inscription;

public class ParticipantInscriptionDto
{
    [Required(ErrorMessage = "Le prénom est obligatoire.")]
    [StringLength(
        50,
        ErrorMessage = "Le prénom ne peut pas dépasser 50 caractères.")]
    public string Prenom { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le nom est obligatoire.")]
    [StringLength(
        50,
        ErrorMessage = "Le nom ne peut pas dépasser 50 caractères.")]
    public string Nom { get; set; } = string.Empty;
}