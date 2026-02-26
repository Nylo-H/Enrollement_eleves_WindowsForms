using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestBunifi.Model;

namespace TestBunifi.DAL
{
    public class ClasseDAL
    {
        public void Insert(Classe classe)
        {
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();

                string sql = @"INSERT INTO classes (libelle, niveau, capacite)
                       VALUES (@libelle, @niveau, @capacite)";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@libelle", classe.Libelle);
                    cmd.Parameters.AddWithValue("@niveau", classe.Niveau);
                    cmd.Parameters.AddWithValue("@capacite", classe.Capacite);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Update(Classe classe)
        {
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();

                string sql = @"UPDATE classes 
                       SET libelle = @libelle, 
                           niveau = @niveau, 
                           capacite = @capacite
                       WHERE id_classe = @id";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@libelle", classe.Libelle);
                    cmd.Parameters.AddWithValue("@niveau", classe.Niveau);
                    cmd.Parameters.AddWithValue("@capacite", classe.Capacite);
                    cmd.Parameters.AddWithValue("@id", classe.Id);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<Classe> GetAll()
        {
            var classes = new List<Classe>();

            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();

                string sql = @"SELECT id_classe, libelle, niveau, capacite
                           FROM classes
                           ORDER BY niveau, libelle";

                using (var cmd = new MySqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        classes.Add(new Classe
                        {
                            Id = reader.GetInt32("id_classe"),
                            Libelle = reader.GetString("libelle"),
                            Niveau = reader.GetString("niveau"),
                            Capacite = reader.GetInt32("capacite")
                        });
                    }
                }
            }

            return classes;
        }

        //Supprimer Classe
        public void Delete(int classeId)
        {
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();

                string sql = @"DELETE FROM classes WHERE id_classe = @id";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", classeId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<ClasseView> GetClassesAvecEffectif(int anneeId)
        {
            var list = new List<ClasseView>();

            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();

                string sql = @"
            SELECT c.id_classe, c.libelle, c.capacite,
                   COUNT(i.id_inscription) AS effectif
            FROM classes c
            LEFT JOIN inscriptions i
              ON i.id_classe = c.id_classe
             AND i.id_annee = @annee
             AND i.statut_inscription = 'INSCRIT'
            GROUP BY c.id_classe, c.libelle, c.capacite
            ORDER BY c.libelle";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@annee", anneeId);

                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            list.Add(new ClasseView
                            {
                                Id = r.GetInt32("id_classe"),
                                Libelle = r.GetString("libelle"),
                                Capacite = r.GetInt32("capacite"),
                                Effectif = r.GetInt32("effectif")
                            });
                        }
                    }
                }
            }
            return list;
        }

    }
}
