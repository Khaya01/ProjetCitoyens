using System;

namespace ProjetCitoyens.Models
{
    public class Activite
    {
        public int Id { get; set; }
        public string Titre { get; set; } = string.Empty;
        public DateTime DateHeure { get; set; }
        public string Lieu { get; set; } = string.Empty;
        public int Capacitemax { get; set; }    
        public int NombreInscrits { get; set; } 
        public int PlaceRestante => Capacitemax - NombreInscrits;

    }
}
