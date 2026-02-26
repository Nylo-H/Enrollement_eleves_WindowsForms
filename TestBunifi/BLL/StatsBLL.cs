using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestBunifi.DAL;

namespace TestBunifi.BLL
{
    public class StatsBLL
    {
        private readonly StatsDAL dal = new StatsDAL();
        private readonly AnneeScolaireBLL anneeBLL = new AnneeScolaireBLL();

        public (int inscrits, int nonInscrits) GetInscriptionStats()
        {
            var annee = anneeBLL.GetAnneeActive();
            return dal.GetInscriptionStats(annee.Id);
        }
        public List<(string Classe, int Effectif)> GetEffectifParClasse()
        {
            var annee = anneeBLL.GetAnneeActive();
            return dal.GetEffectifParClasse(annee.Id);
        }

        public int GetTotalEleves()
        {
            return dal.GetTotalEleves();
        }

        public int GetTotalUsers()
        {
            return dal.GetTotalUsers();
        }

    }
}
