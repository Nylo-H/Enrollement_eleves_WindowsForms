using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestBunifi.DAL;
using TestBunifi.Model;

namespace TestBunifi.BLL
{
    public class UserBLL
    {
        private readonly UserDAL userDAL = new UserDAL();

        //Service pour se connecter
        public User Login(string username, string password)
        {
            var user = userDAL.GetByUsername(username);
            if (user == null)
                return null;

            return BCrypt.Net.BCrypt.Verify(password, user.PasswordHash)
                ? user
                : null;
        }

        //Service pour ajouter un User
        public void Register(
            string username,
            string nom,
            string prenom,
            string role,
            string password,
            string photoPath,
            string sexe)
        {
            if (string.IsNullOrWhiteSpace(username) || password.Length < 6)
                throw new Exception("INVALID_INPUT");

            var user = new User
            {
                Username = username,
                Nom = nom,
                Prenom = prenom,
                Role = role,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
                PhotoPath = photoPath,
                Sexe = sexe
            };

            userDAL.Insert(user);
        }

        //Service pour Recuperer les Users
        public List<User> GetAllUsers()
        {
            return userDAL.GetAll();
        }

        //Service pour Modifier un User
        public void UpdateUser(int id, string username, string nom, string prenom, string password, string role, string sexe, string photoPath)
        {
            string passwordHash = string.IsNullOrWhiteSpace(password) ? null : BCrypt.Net.BCrypt.HashPassword(password);
            userDAL.Update(id, username, nom, prenom, passwordHash, role, sexe, photoPath);
        }

        //Service pour Supprimer un User
        public void DeleteUser(int id)
        {
            userDAL.Delete(id);
        }

    }
}
