using System;
using System.Collections.Generic;

namespace ProjetCitoyens.Models;

public partial class ActivityRequestDocument
{
    public int Id { get; set; }

    public int IdActivityRequest { get; set; }

    public string NomFichier { get; set; } = null!;

    public string CheminFichier { get; set; } = null!;

    public string TypeMime { get; set; } = null!;

    public ulong Taille { get; set; }

    public DateTime DateAjout { get; set; }

    public bool EstImagePrincipale { get; set; }

    public virtual ActivityRequest IdActivityRequestNavigation { get; set; } = null!;
}
