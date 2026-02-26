using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using TestBunifi.DAL;
using TestBunifi.Model;

namespace TestBunifi.BLL
{
    public class StudentBLL
    {
        private readonly StudentDAL eleveDAL = new StudentDAL();
        private readonly InscriptionBLL inscriptionBLL = new InscriptionBLL();

        public List<Eleve> GetAllEleves()
        {
            return eleveDAL.GetAll();
        }

        public void AddEleve(Eleve e)
        {
            // Règles métier minimales
            if (string.IsNullOrWhiteSpace(e.NomTuteur) ||
                string.IsNullOrWhiteSpace(e.Nom) ||
                string.IsNullOrWhiteSpace(e.Prenom))
            {
                throw new System.Exception("INVALID_INPUT");
            }

            eleveDAL.Insert(e);
        }

        public void UpdateEleve(Eleve e)
        {
            if (e.Id <= 0)
                throw new System.Exception("INVALID_ID");

            eleveDAL.Update(e);
        }

        public void DeleteEleve(int id)
        {
            eleveDAL.Delete(id);
        }

        public Eleve GetById(int id)
        {
            if (id <= 0)
                throw new Exception("INVALID_ID");

            var eleve = eleveDAL.GetById(id);

            if (eleve == null)
                throw new Exception("ELEVE_INTROUVABLE");

            return eleve;
        }

        public void RefuserEleve(int eleveId)
        {
            // 1️⃣ Vérifie l’élève existe
            var e = GetById(eleveId);
            if (e == null) throw new Exception("ELEVE_INEXISTANT");

            // 2️⃣ Met à jour le statut enrôlement
            eleveDAL.RefuserEleve(eleveId);

            // 3️⃣ Annule l’inscription si elle existe
            var annee = new AnneeScolaireBLL().GetAnneeActive();
            inscriptionBLL.AnnulerInscriptionParEleve(eleveId, annee.Id);
        }

        public void RehabiliterEleve(int eleveId)
        {
            // 1️⃣ Vérifie l’élève existe
            var e = GetById(eleveId);
            if (e == null) throw new Exception("ELEVE_INEXISTANT");

            // 2️⃣ Met à jour le statut enrôlement
            eleveDAL.RehabiliterEleve(eleveId);

            // 3️⃣ Réactive l'inscription annulée si elle existe
            var annee = new AnneeScolaireBLL().GetAnneeActive();
            try
            {
                inscriptionBLL.ReactiverInscriptionParEleve(eleveId, annee.Id);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public void SupprimerEleve(int eleveId)
        {
            var eleve = GetById(eleveId);
            if (eleve == null)
                throw new Exception("ELEVE_INEXISTANT");

            var inscriptionDAL = new InscriptionDAL();

            //  Cas 1 : l’élève a une inscription (actuelle ou historique)
            if (inscriptionDAL.EleveAUneInscription(eleveId))
            {
                //  Interdiction de suppression
                //  On applique une exclusion logique
                eleveDAL.RefuserEleve(eleveId);

                // Annule inscription active si existe
                var annee = new AnneeScolaireBLL().GetAnneeActive();
                inscriptionDAL.AnnulerInscriptionEleve(eleveId, annee.Id);

                throw new Exception("ELEVE_REFUSE_PAS_SUPPRIME");
            }

            //  Cas 2 : jamais inscrit donc suppression physique
            eleveDAL.Delete(eleveId);
        }





    }
}
