using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProjetCitoyens.Models;

public static class StatutInscription
{
    public const string EnAttente = "En Attente";
    public const string Confirmee = "Confirmee";
    public const string Annulee = "Annulee";
}