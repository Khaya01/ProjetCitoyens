using System.ComponentModel.DataAnnotations;
using ProjetCitoyens.Models;

namespace ProjetCitoyens.ViewModels;

public class CreerActiviteViewModel
{
    [Required(ErrorMessage = "Le titre est obligatoire.")]
    [StringLength(100, ErrorMessage = "Le titre ne peut pas dépasser 100 caractères.")]
    public string Titre { get; set; } = string.Empty;

    [Required(ErrorMessage = "La catégorie est obligatoire.")]
    public string Categorie { get; set; } = CategorieActivite.Autre;

    [Required(ErrorMessage = "La description est obligatoire.")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "La date et l’heure sont obligatoires.")]
    public DateTime? DateHeure { get; set; } = DateTime.Now.AddDays(1);

    [Required(ErrorMessage = "Le lieu est obligatoire.")]
    [StringLength(255, ErrorMessage = "Le lieu ne peut pas dépasser 255 caractères.")]
    public string Lieu { get; set; } = string.Empty;

    // Filled by the address search (SelecteurAdresse), never typed by the admin.
    // No [Required]: CreerActiviteAsync already checks them and shows a clearer message.
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }

    [Required(ErrorMessage = "La capacité maximale est obligatoire.")]
    [Range(1, 10000, ErrorMessage = "La capacité doit être comprise entre 1 et 10 000.")]
    public int? CapaciteMax { get; set; }

    [StringLength(255, ErrorMessage = "La référence de l’image ne peut pas dépasser 255 caractères.")]
    public string? Image { get; set; }
}