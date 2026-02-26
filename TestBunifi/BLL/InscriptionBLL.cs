using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestBunifi.DAL;
using TestBunifi.Model;

namespace TestBunifi.BLL
{
    public class InscriptionBLL
    {
        private readonly InscriptionDAL dal = new InscriptionDAL();
        private readonly AnneeScolaireBLL anneeBLL = new AnneeScolaireBLL();
        private readonly ClasseBLL classeBLL = new ClasseBLL();

        public Inscription GetEtatInscription(int eleveId)
        {
            var annee = anneeBLL.GetAnneeActive();
            return dal.GetInscriptionActive(eleveId, annee.Id);
        }

        // ✅ Inscrire ou réinscrire
        //public void Inscrire(int eleveId, int classeId)
        //{
        //    var annee = anneeBLL.GetAnneeActive();

        //    // capacité classe
        //    if (classeBLL.ClasseEstPleine(classeId, annee.Id))
        //        throw new Exception("CLASSE_PLEINE");

        //    // inscription existante ?
        //    bool existe = dal.EleveDejaInscrit(eleveId, annee.Id);

        //    if (!existe)
        //    {
        //        // CAS 1 : jamais inscrit
        //        dal.Insert(eleveId, classeId, annee.Id);
        //        return;
        //    }

        //    // CAS 2 : inscription existe (INSCRIT ou ANNULE)
        //    var inscription = dal.GetInscriptionActive(eleveId, annee.Id);

        //    if (inscription != null)
        //        throw new Exception("ELEVE_DEJA_INSCRIT");

        //    // CAS 3 : ANNULÉ → réactivation
        //    var ancienne = dal.GetInscriptionHistorique(eleveId, annee.Id);
        //    dal.ReactiverInscription(ancienne.Id, classeId);
        //}

        public void Inscrire(int eleveId, int classeId)
        {
            var annee = anneeBLL.GetAnneeActive();
            var eleve = new StudentBLL().GetById(eleveId);

            if (eleve == null)
                throw new Exception("ELEVE_INEXISTANT");

            // 🔒 Vérifie si l'élève est refusé
            if (eleve.StatutEnrolement == "Refuse")
                throw new Exception("ELEVE_REFUSE"); // interdit de s'inscrire

            // 🔒 Vérifie la capacité de la classe
            if (classeBLL.ClasseEstPleine(classeId, annee.Id))
                throw new Exception("CLASSE_PLEINE");

            // 🔍 Vérifie si une inscription existe pour cette année
            bool dejaInscrit = dal.EleveDejaInscrit(eleveId, annee.Id);

            if (!dejaInscrit)
            {
                // CAS 1 : jamais inscrit → on ajoute une nouvelle inscription
                dal.Insert(eleveId, classeId, annee.Id);
                return;
            }

            // 🔍 Récupère l'inscription active
            var inscriptionActive = dal.GetInscriptionActive(eleveId, annee.Id);
            if (inscriptionActive != null)
            {
                // CAS 2 : déjà inscrit → on lève une exception
                throw new Exception("ELEVE_DEJA_INSCRIT");
            }

            // CAS 3 : inscription annulée → réactivation
            var inscriptionHistorique = dal.GetInscriptionHistorique(eleveId, annee.Id);
            if (inscriptionHistorique == null)
                throw new Exception("INSCRIPTION_HISTORIQUE_INEXISTANTE");

            dal.ReactiverInscription(inscriptionHistorique.Id, classeId);
        }


        public void ChangerClasse(int inscriptionId, int nouvelleClasseId)
        {
            var inscription = dal.GetById(inscriptionId);
            if (inscription == null)
                throw new Exception("INSCRIPTION_INEXISTANTE");

            if (classeBLL.ClasseEstPleine(nouvelleClasseId, inscription.AnneeId))
                throw new Exception("CLASSE_PLEINE");

            dal.UpdateClasse(inscriptionId, nouvelleClasseId);
        }

        public void AnnulerInscription(int inscriptionId)
        {
            dal.Annuler(inscriptionId);
        }

        public Inscription GetInscriptionActive(int eleveId)
        {
            var annee = anneeBLL.GetAnneeActive();
            return dal.GetInscriptionActive(eleveId, annee.Id);
        }

        public void AnnulerInscriptionParEleve(int eleveId, int anneeId)
        {
            var inscription = GetInscriptionActive(eleveId);
            if (inscription == null)
                throw new Exception("INSCRIPTION_INTROUVABLE");
            dal.AnnulerInscriptionEleve(eleveId, anneeId);

        }

        public void ReactiverInscriptionParEleve(int eleveId, int anneeId)
        {
            // Cherche l'inscription existante (statut = ANNULE)
            var inscription = dal.GetInscriptionHistorique(eleveId, anneeId);

            if (inscription == null)
                throw new Exception("INSCRIPTION_INTROUVABLE");

            dal.ReactiverInscription(inscription.Id, inscription.ClasseId);
        }

    }
}
