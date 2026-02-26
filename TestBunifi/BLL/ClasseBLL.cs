using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestBunifi.DAL;
using TestBunifi.Model;

namespace TestBunifi.BLL
{
    public class ClasseBLL
    {
        private ClasseDAL dal = new ClasseDAL();
        private InscriptionDAL inscriptionDal = new InscriptionDAL();

        public Classe GetClasse(int classeId)
        {
            return dal.GetAll().FirstOrDefault(c => c.Id == classeId);
        }

        public bool ClasseEstPleine(int classeId, int anneeId)
        {
            var classe = GetClasse(classeId);
            if (classe == null)
                throw new Exception("CLASSE_INEXISTANTE");

            int inscrits = inscriptionDal.GetNombreInscritsClasse(classeId, anneeId);

            return inscrits >= classe.Capacite;
        }

        // Ajouter une classe
        public void AjouterClasse(Classe classe)
        {
            if (string.IsNullOrWhiteSpace(classe.Libelle))
                throw new Exception("LIBELLE_OBLIGATOIRE");

            if (classe.Capacite <= 0)
                throw new Exception("CAPACITE_INVALIDE");

            dal.Insert(classe);
        }

        // Modifier une classe
        public void ModifierClasse(Classe classe)
        {
            if (classe.Id <= 0)
                throw new Exception("ID_INVALIDE");

            if (string.IsNullOrWhiteSpace(classe.Libelle))
                throw new Exception("LIBELLE_OBLIGATOIRE");

            if (classe.Capacite <= 0)
                throw new Exception("CAPACITE_INVALIDE");

            dal.Update(classe);
        }

        // Récupérer toutes les classes
        public List<Classe> GetAllClasses()
        {
            return dal.GetAll();
        }

        // Supprimer une classe
        public void SupprimerClasse(int classeId)
        {
            if (classeId <= 0)
                throw new Exception("ID_INVALIDE");

            dal.Delete(classeId);
        }

        //Trié les Classes

        public List<ClasseView> GetClassesFiltrees(string filtre)
        {
            var annee = new AnneeScolaireBLL().GetAnneeActive();
            var classes = new ClasseDAL().GetClassesAvecEffectif(annee.Id);

            if (string.IsNullOrWhiteSpace(filtre))
                return classes;

            filtre = filtre.ToLower();
            return classes
                .Where(c => c.Libelle.ToLower().Contains(filtre))
                .ToList();
        }


    }
}
