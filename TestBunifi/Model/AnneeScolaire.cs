using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestBunifi.Model
{
    public class AnneeScolaire
    {
      
            public int Id { get; set; }
            public string Libelle { get; set; }
            public DateTime DateDebut { get; set; }
            public DateTime DateFin { get; set; }
            public bool Active { get; set; }


    }
}
