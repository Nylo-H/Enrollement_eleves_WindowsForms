using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestBunifi.Model
{
    public class Inscription
    {
        public int Id { get; set; }
        public int EleveId { get; set; }
        public int ClasseId { get; set; }
        public int AnneeId { get; set; }
        public DateTime DateInscription { get; set; }
        public string StatutInscription { get; set; }

        // Champs de lecture (JOIN)
        public string ClasseLibelle { get; set; }
        public string AnneeLibelle { get; set; }
    }
}
