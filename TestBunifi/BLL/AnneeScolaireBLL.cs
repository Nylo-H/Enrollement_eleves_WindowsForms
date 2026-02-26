using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestBunifi.DAL;
using TestBunifi.Model;

namespace TestBunifi.BLL
{
    public class AnneeScolaireBLL
    {
        private AnneeScolaireDAL dal = new AnneeScolaireDAL();

        public AnneeScolaire GetAnneeActive()
        {
            var annee = dal.GetAnneeActive();

            if (annee == null)
                throw new Exception("AUCUNE_ANNEE_ACTIVE");

            return annee;
        }
    }
}
