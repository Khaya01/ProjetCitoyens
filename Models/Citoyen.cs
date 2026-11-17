using System;
using System.Collections.Generic;

namespace ProjetCitoyens.Models;

public partial class Citoyen
{
    public int Id { get; set; }

    public string Nom { get; set; } = null!;

    public string Prenom { get; set; } = null!;

    public string Courriel { get; set; } = null!;

    public virtual ICollection<Inscription> Inscriptions { get; set; } = new List<Inscription>();
}
