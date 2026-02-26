using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestBunifi.Model
{
    public class Eleve
    {
        public int Id { get; set; }
        public string Matricule { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public string Sexe { get; set; }
        public DateTime DateNaissance { get; set; }
        public string LieuNaissance { get; set; }
        public string Adresse { get; set; }
        public string NomTuteur { get; set; }
        public string TelephoneTuteur { get; set; }
        public string PhotoPath { get; set; }
        public DateTime DateEnrolement { get; set; }
        public string StatutEnrolement { get; set; }

        //Pour afficher le statut d'inscription
        public string StatutInscription { get; set; }
        public string ClasseLibelle { get; set; }
    }
}


