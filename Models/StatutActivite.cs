using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProjetCitoyens.Models;

public static class StatutActivite
{
    public const string Ouverte = "Ouverte";
    public const string Complete = "Complète";
    public const string Annulee = "Annulée";
    public const string Passee = "Passée";
}