using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProjetCitoyens.Models;

[Table("log_audit")]
public partial class LogAudit
{
    [Key]
    [Column("ID")]
    public int Id { get; set; }

    [Column("Action_Type")]
    [StringLength(100)]
    public string ActionType { get; set; } = null!;

    [Column(TypeName = "text")]
    public string Description { get; set; } = null!;

    [Column(TypeName = "timestamp")]
    public DateTime? DateHeure { get; set; }

    [Column("ID_Utilisateur")]
    public int? IdUtilisateur { get; set; }
}
