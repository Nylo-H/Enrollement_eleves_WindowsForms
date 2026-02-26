using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestBunifi.Model
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public string Role { get; set; }
        public string PasswordHash { get; set; }

        public string Sexe { get; set; }
        public string PhotoPath { get; set; }
    }
}
