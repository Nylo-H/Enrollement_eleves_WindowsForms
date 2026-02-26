using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestBunifi.Model;

namespace TestBunifi.DAL
{
    public class StudentDAL
    {
        public List<Eleve> GetAll()
        {
            List<Eleve> eleves = new List<Eleve>();

            string sql = @"
                SELECT 
                    id_eleve,
                    matricule,
                    nom,
                    prenom,
                    sexe,
                    date_naissance,
                    lieu_naissance,
                    adresse,
                    nom_tuteur,
                    telephone_tuteur,
                    photo_path,
                    date_enrolement,
                    statut_enrolement
                FROM eleves";

            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();

                using (var cmd = new MySqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        eleves.Add(new Eleve
                        {
                            Id = reader.GetInt32("id_eleve"),
                            Matricule = reader.GetString("matricule"),
                            Nom = reader.GetString("nom"),
                            Prenom = reader.GetString("prenom"),
                            Sexe = reader.GetString("sexe"),
                            DateNaissance = reader.GetDateTime("date_naissance"),
                            LieuNaissance = reader.GetString("lieu_naissance"),
                            Adresse = reader.GetString("adresse"),
                            NomTuteur = reader.GetString("nom_tuteur"),
                            TelephoneTuteur = reader.GetString("telephone_tuteur"),
                            PhotoPath = reader["photo_path"] as string,
                            DateEnrolement = reader.GetDateTime("date_enrolement"),
                            StatutEnrolement = reader.GetString("statut_enrolement")
                        });
                    }
                }
            }

            return eleves;
        }

        //Insertion d'un élève
        public void Insert(Eleve e)
        {
            string sql = @"
                INSERT INTO eleves
                (nom, prenom, sexe, date_naissance, lieu_naissance,
                 adresse, nom_tuteur, telephone_tuteur, photo_path,
                 date_enrolement, statut_enrolement)
                VALUES
                (@nom, @prenom, @sexe, @dateN, @lieuN,
                 @adresse, @nomTuteur, @telTuteur, @photo,
                 @dateE, @statut)";

            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@nom", e.Nom);
                    cmd.Parameters.AddWithValue("@prenom", e.Prenom);
                    cmd.Parameters.AddWithValue("@sexe", e.Sexe);
                    cmd.Parameters.AddWithValue("@dateN", e.DateNaissance);
                    cmd.Parameters.AddWithValue("@lieuN", e.LieuNaissance);
                    cmd.Parameters.AddWithValue("@adresse", e.Adresse);
                    cmd.Parameters.AddWithValue("@nomTuteur", e.NomTuteur);
                    cmd.Parameters.AddWithValue("@telTuteur", e.TelephoneTuteur);
                    cmd.Parameters.AddWithValue("@photo", e.PhotoPath);
                    cmd.Parameters.AddWithValue("@dateE", e.DateEnrolement);
                    cmd.Parameters.AddWithValue("@statut", e.StatutEnrolement);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        //Mis à jour d'un élève
        public void Update(Eleve e)
        {
            string sql = @"
                UPDATE eleves SET
                    matricule = @matricule,
                    nom = @nom,
                    prenom = @prenom,
                    sexe = @sexe,
                    date_naissance = @dateN,
                    lieu_naissance = @lieuN,
                    adresse = @adresse,
                    nom_tuteur = @nomTuteur,
                    telephone_tuteur = @telTuteur,
                    photo_path = @photo,
                    statut_enrolement = @statut
                WHERE id_eleve = @id";

            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", e.Id);
                    cmd.Parameters.AddWithValue("@matricule", e.Matricule);
                    cmd.Parameters.AddWithValue("@nom", e.Nom);
                    cmd.Parameters.AddWithValue("@prenom", e.Prenom);
                    cmd.Parameters.AddWithValue("@sexe", e.Sexe);
                    cmd.Parameters.AddWithValue("@dateN", e.DateNaissance);
                    cmd.Parameters.AddWithValue("@lieuN", e.LieuNaissance);
                    cmd.Parameters.AddWithValue("@adresse", e.Adresse);
                    cmd.Parameters.AddWithValue("@nomTuteur", e.NomTuteur);
                    cmd.Parameters.AddWithValue("@telTuteur", e.TelephoneTuteur);
                    cmd.Parameters.AddWithValue("@photo", e.PhotoPath);
                    cmd.Parameters.AddWithValue("@statut", e.StatutEnrolement);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        //Suppression d'un élève

        public void Delete(int id)
        {
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();

                using (var cmd = new MySqlCommand(
                    "DELETE FROM eleves WHERE id_eleve = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public Eleve GetById(int id)
        {
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();

                string sql = @"
        SELECT id_eleve, matricule, nom, prenom, sexe,
               date_naissance, lieu_naissance, adresse,
               nom_tuteur, telephone_tuteur, photo_path,
               date_enrolement, statut_enrolement
        FROM eleves
        WHERE id_eleve = @id";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);

                    using (var r = cmd.ExecuteReader())
                    {
                        if (!r.Read()) return null;

                        return new Eleve
                        {
                            Id = r.GetInt32("id_eleve"),
                            Matricule = r.GetString("matricule"),
                            Nom = r.GetString("nom"),
                            Prenom = r.GetString("prenom"),
                            Sexe = r.GetString("sexe"),
                            DateNaissance = r.GetDateTime("date_naissance"),
                            LieuNaissance = r.GetString("lieu_naissance"),
                            Adresse = r.GetString("adresse"),
                            NomTuteur = r.GetString("nom_tuteur"),
                            TelephoneTuteur = r.GetString("telephone_tuteur"),
                            PhotoPath = r["photo_path"] as string,
                            DateEnrolement = r.GetDateTime("date_enrolement"),
                            StatutEnrolement = r.GetString("statut_enrolement")
                        };
                    }
                }
            }
        }

        public void RefuserEleve(int eleveId)
        {
            using (var conn = DbConnection.GetConnection())
            {
                    conn.Open();

                string sql = @"UPDATE eleves
                       SET statut_enrolement = 'Refuse'
                       WHERE id_eleve = @id";

                using (var cmd = new MySqlCommand(sql, conn))
                {

                    cmd.Parameters.AddWithValue("@id", eleveId);
                    cmd.ExecuteNonQuery();
                }

            }
        }

        public void RehabiliterEleve(int eleveId)
        {
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();

                string sql = @"UPDATE eleves
                       SET statut_enrolement = 'Valide'
                       WHERE id_eleve = @id";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", eleveId);
                    cmd.ExecuteNonQuery();
                }
            }
        }



    }
}
