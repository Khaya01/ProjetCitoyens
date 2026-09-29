using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProjetCitoyens.Models;

[Table("utilisateur")]
[Index("Identifiant", Name = "Identifiant", IsUnique = true)]
public partial class Utilisateur
{
    [Key]
    [Column("ID")]
    public int Id { get; set; }

    [StringLength(150)]
    public string Identifiant { get; set; } = null!;

    [StringLength(255)]
    public string MotDePasseHash { get; set; } = null!;

    [StringLength(50)]
    public string Role { get; set; } = null!;
}
