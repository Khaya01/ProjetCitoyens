using System;
using System.Collections.Generic;

namespace ProjetCitoyens.Models;

public partial class Inscription
{
    public int Id { get; set; }

    public int IdActivite { get; set; }

    public int IdCitoyen { get; set; }

    public DateTime DateInscription { get; set; }

    public StatutInscription Statut { get; set; }

    public virtual Activite IdActiviteNavigation { get; set; } = null!;

    public virtual Citoyen IdCitoyenNavigation { get; set; } = null!;
    
    public bool IsVerified { get; set; } = false;

    public virtual ICollection<ParticipantInscription> ParticipantInscriptions { get; set; } = new List<ParticipantInscription>();
    //public DateTime? EmailVerifiedAtUtc { get; set; }
}
