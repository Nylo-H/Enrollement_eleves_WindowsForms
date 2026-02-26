using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using TestBunifi.Model;

namespace TestBunifi.DAL
{
    public class UserDAL
    {   

        // Récupérer un utilisateur par son Username
        public User GetByUsername(string username)
        {
            try
            {
                using (var conn = DbConnection.GetConnection())
                {
                    conn.Open();
                    string sql = "SELECT * FROM users WHERE username = @username";

                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@username", username);

                        using (var r = cmd.ExecuteReader())
                        {
                            if (!r.Read()) return null;

                            return new User
                            {
                                Id = r.GetInt32("id"),
                                Username = r.GetString("username"),
                                Nom = r.GetString("nom"),
                                Prenom = r.GetString("prenom"),
                                Role = r.GetString("role"),
                                Sexe = r.GetString("sexe"),
                                PasswordHash = r.GetString("password_hash"),
                                PhotoPath = r["photo_path"] as string
                            };
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                // Loguer l'erreur ici (ex: NLog, Serilog)
                throw new Exception("Erreur lors de la récupération de l'utilisateur : " + ex.Message);
            }
            catch (Exception ex)
            {
                throw new Exception("Une erreur inattendue est survenue : " + ex.Message);
            }
        }

        // Ajouter un Utilisateur
        public void Insert(User user)
        {
            try
            {
                using (var conn = DbConnection.GetConnection())
                {
                    conn.Open();

                    string sql = @"INSERT INTO users 
                                (username, nom, prenom, role, password_hash, photo_path, sexe) 
                                VALUES (@u, @n, @p, @r, @h, @ph, @s)";

                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@u", user.Username);
                        cmd.Parameters.AddWithValue("@n", user.Nom);
                        cmd.Parameters.AddWithValue("@p", user.Prenom);
                        cmd.Parameters.AddWithValue("@r", user.Role);
                        cmd.Parameters.AddWithValue("@h", user.PasswordHash);
                        cmd.Parameters.AddWithValue("@ph", user.PhotoPath);
                        cmd.Parameters.AddWithValue("@s", user.Sexe);

                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                throw new Exception("USERNAME_ALREADY_EXISTS");
            }
            catch (MySqlException ex)
            {
                throw new Exception("Erreur SQL lors de l'insertion : " + ex.Message);
            }
            catch (Exception ex)
            {
                throw new Exception("Erreur lors de la création du compte : " + ex.Message);
            }
        }

        // Lister les Utilisateurs pour le gridView
        public List<User> GetAll()
        {
            List<User> users = new List<User>();

            try
            {
                using (var conn = DbConnection.GetConnection())
                {
                    conn.Open();

                    string sql = @"SELECT id, username, nom, prenom, role, photo_path, sexe 
                                 FROM users";

                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                users.Add(new User
                                {
                                    Id = reader.GetInt32("id"),
                                    Username = reader.GetString("username"),
                                    Nom = reader.GetString("nom"),
                                    Prenom = reader.GetString("prenom"),
                                    Sexe = reader.GetString("sexe"),
                                    Role = reader.GetString("role"),
                                    PhotoPath = reader["photo_path"] as string
                                });
                            }
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                throw new Exception("Erreur lors du chargement de la liste : " + ex.Message);
            }
            catch (Exception ex)
            {
                throw new Exception("Erreur de récupération des données : " + ex.Message);
            }

            return users;
        }

        //Methode pour Modifier un User
        public void Update(int id, string username, string nom, string prenom, string passwordHash, string role, string sexe, string photoPath)
        {
            string sql;
            if (string.IsNullOrEmpty(passwordHash))
            {
                sql = @"UPDATE users SET
                    username = @username,
                    nom = @nom,
                    prenom = @prenom,
                    role = @role,
                    sexe = @sexe,
                    photo_path = @photo
                WHERE id = @id";
            }
            else
            {
                sql = @"UPDATE users SET
                    username = @username,
                    nom = @nom,
                    prenom = @prenom,
                    password_hash = @password,
                    role = @role,
                    sexe = @sexe,
                    photo_path = @photo
                WHERE id = @id";
            }

            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@nom", nom);
                    cmd.Parameters.AddWithValue("@prenom", prenom);
                    cmd.Parameters.AddWithValue("@role", role);
                    cmd.Parameters.AddWithValue("@sexe", sexe);
                    cmd.Parameters.AddWithValue("@photo", photoPath);

                    if (!string.IsNullOrEmpty(passwordHash))
                        cmd.Parameters.AddWithValue("@password", passwordHash);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        //Methode pour Supprimer un User
        public void Delete(int id)
        {
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();

                using (var cmd = new MySqlCommand(
                    "DELETE FROM users WHERE id = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }


    }
}