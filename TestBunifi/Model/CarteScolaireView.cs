using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestBunifi.Model
{
    public class CarteScolaireView
    {
        public string NomComplet { get; set; }
        public string Matricule { get; set; }
        public string Classe { get; set; }
        public string Annee { get; set; }
        public string PhotoPath { get; set; }

        public string LogoEcolePath { get; set; }
        public string CouleurFondHex { get; set; } 
    }
}
