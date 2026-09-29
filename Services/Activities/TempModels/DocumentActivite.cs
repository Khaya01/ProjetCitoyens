using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProjetCitoyens.Models;

[Table("document_activite")]
[Index("IdActivite", Name = "fk_doc_activite")]
public partial class DocumentActivite
{
    [Key]
    [Column("ID")]
    public int Id { get; set; }

    [Column("ID_Activite")]
    public int IdActivite { get; set; }

    [StringLength(255)]
    public string NomFichier { get; set; } = null!;

    [StringLength(500)]
    public string CheminFichier { get; set; } = null!;

    [ForeignKey("IdActivite")]
    [InverseProperty("DocumentActivites")]
    public virtual Activite IdActiviteNavigation { get; set; } = null!;
}
