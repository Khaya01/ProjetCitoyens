using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProjetCitoyens.Models;

[Table("inscription")]
[Index("IdActivite", Name = "fk_activite")]
[Index("IdCitoyen", Name = "fk_citoyen")]
public partial class Inscription
{
    [Key]
    [Column("ID")]
    public int Id { get; set; }

    [Column("ID_Activite")]
    public int IdActivite { get; set; }

    [Column("ID_Citoyen")]
    public int IdCitoyen { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateInscription { get; set; }

    [StringLength(50)]
    public string Statut { get; set; } = null!;

    [ForeignKey("IdActivite")]
    [InverseProperty("Inscriptions")]
    public virtual Activite IdActiviteNavigation { get; set; } = null!;

    [ForeignKey("IdCitoyen")]
    [InverseProperty("Inscriptions")]
    public virtual Citoyen IdCitoyenNavigation { get; set; } = null!;
}
