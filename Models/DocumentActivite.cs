using System;
using System.Collections.Generic;

namespace ProjetCitoyens.Models;

public partial class DocumentActivite
{
    public int Id { get; set; }

    public int IdActivite { get; set; }

    public string NomFichier { get; set; } = null!;

    public string CheminFichier { get; set; } = null!;

    public virtual Activite IdActiviteNavigation { get; set; } = null!;
}
