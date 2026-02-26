using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestBunifi.Model
{
    public class ClasseView
    {
        public int Id { get; set; }
        public string Libelle { get; set; }
        public int Capacite { get; set; }
        public int Effectif { get; set; }

        public int PlacesRestantes => Capacite - Effectif;

        public string Display
            => $"{Libelle} ({PlacesRestantes} places / {Capacite})";
    }
}
