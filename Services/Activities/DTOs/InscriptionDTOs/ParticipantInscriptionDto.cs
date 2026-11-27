using System.ComponentModel.DataAnnotations;

namespace ProjetCitoyens.Services.Activities.DTOs.InscriptionDTOs;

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

    [EmailAddress(ErrorMessage = "L'adresse courriel n'est pas valide.")]
    [StringLength(
        255,
        ErrorMessage = "L'adresse courriel ne peut pas dépasser 255 caractères.")]
    public string? Email { get; set; }
}