using System;
using System.Collections.Generic;

namespace ProjetCitoyens.Models;

public partial class Activite
{
    public int Id { get; set; }

    public string Titre { get; set; } = null!;

    public string Categorie { get; set; } = "Autre";

    public string Description { get; set; } = null!;

    public DateTime DateHeure { get; set; }

    public string Location { get; set; } = null!;

    public int CapaciteMax { get; set; }

    public string Statut { get; set; } = null!;

    public string? Image { get; set; }

    public decimal? Latitude { get; set; }

    public decimal? Longitude { get; set; }

    public virtual ICollection<DocumentActivite> DocumentActivites { get; set; } = new List<DocumentActivite>();

    public virtual ICollection<Inscription> Inscriptions { get; set; } = new List<Inscription>();
}
