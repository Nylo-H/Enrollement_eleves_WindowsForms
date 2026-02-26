using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestBunifi.Model;

namespace TestBunifi.BLL
{
    public class CarteScolaireBLL
    {
        private readonly StudentBLL eleveBLL = new StudentBLL();
        private readonly InscriptionBLL inscriptionBLL = new InscriptionBLL();
        private readonly AnneeScolaireBLL anneeBLL = new AnneeScolaireBLL();

        public CarteScolaireView GetCarte(int eleveId)
        {
            var eleve = eleveBLL.GetById(eleveId);
            var inscription = inscriptionBLL.GetInscriptionActive(eleveId);
            var annee = anneeBLL.GetAnneeActive();

            if (inscription == null)
                throw new Exception("ELEVE_NON_INSCRIT");

            return new CarteScolaireView
            {
                NomComplet = $"{eleve.Nom} {eleve.Prenom}",
                Matricule = eleve.Matricule,
                Classe = inscription.ClasseLibelle,
                Annee = annee.Libelle,
                PhotoPath = eleve.PhotoPath,
                LogoEcolePath = @"Assets\logo_ecole.png",
                CouleurFondHex = "#1976D2"
            };
        }
    }
}
