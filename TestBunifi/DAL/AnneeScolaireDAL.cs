using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestBunifi.Model;

namespace TestBunifi.DAL
{
    public class AnneeScolaireDAL
    {
        public AnneeScolaire GetAnneeActive()
        {
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();

                string sql = @"SELECT id_annee, libelle, date_debut, date_fin, active
                           FROM annees_scolaires
                           WHERE active = 1";

                using (var cmd = new MySqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                        return null;

                    return new AnneeScolaire
                    {
                        Id = reader.GetInt32("id_annee"),
                        Libelle = reader.GetString("libelle"),
                        DateDebut = reader.GetDateTime("date_debut"),
                        DateFin = reader.GetDateTime("date_fin"),
                        Active = reader.GetBoolean("active")
                    };
                }
            }
        }

        public List<AnneeScolaire> GetAll()
        {
            var list = new List<AnneeScolaire>();

            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();

                string sql = @"SELECT id_annee, libelle, date_debut, date_fin, active
                           FROM annees_scolaires
                           ORDER BY date_debut DESC";

                using (var cmd = new MySqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new AnneeScolaire
                        {
                            Id = reader.GetInt32("id_annee"),
                            Libelle = reader.GetString("libelle"),
                            DateDebut = reader.GetDateTime("date_debut"),
                            DateFin = reader.GetDateTime("date_fin"),
                            Active = reader.GetBoolean("active")
                        });
                    }
                }
            }

            return list;
        }
    }
}
