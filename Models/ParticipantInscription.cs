using System;
using System.Collections.Generic;

namespace ProjetCitoyens.Models;

public partial class ParticipantInscription
{
    public int Id { get; set; }

    public int IdInscription { get; set; }

    public string Nom { get; set; } = null!;

    public string Prenom { get; set; } = null!;

    public virtual Inscription IdInscriptionNavigation { get; set; } = null!;
}
