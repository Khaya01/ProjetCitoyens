using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProjetCitoyens.Models;

[Table("activite")]
public partial class Activite
{
    [Key]
    [Column("ID")]
    public int Id { get; set; }

    [StringLength(100)]
    public string Titre { get; set; } = null!;

    [Column(TypeName = "text")]
    public string Description { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime DateHeure { get; set; }

    [StringLength(255)]
    public string Location { get; set; } = null!;

    public double Latitude { get; set; }

    public double Longitude { get; set; }

    public int CapaciteMax { get; set; }

    [StringLength(50)]
    public string Statut { get; set; } = null!;

    [StringLength(255)]
    public string? Image { get; set; }

    [InverseProperty("IdActiviteNavigation")]
    public virtual ICollection<DocumentActivite> DocumentActivites { get; set; } = new List<DocumentActivite>();

    [InverseProperty("IdActiviteNavigation")]
    public virtual ICollection<Inscription> Inscriptions { get; set; } = new List<Inscription>();
}
