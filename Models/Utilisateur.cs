using System;
using System.Collections.Generic;

namespace ProjetCitoyens.Models;

public partial class Utilisateur
{
    public int Id { get; set; }

    public string Identifiant { get; set; } = null!;

    public string MotDePasseHash { get; set; } = null!;

    public string Role { get; set; } = null!;
}
