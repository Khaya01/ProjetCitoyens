using System;
using System.Collections.Generic;

namespace ProjetCitoyens.Models;

public partial class LogAudit
{
    public int Id { get; set; }

    public string ActionType { get; set; } = null!;

    public string Description { get; set; } = null!;

    public DateTime? DateHeure { get; set; }

    public int? IdUtilisateur { get; set; }
}
