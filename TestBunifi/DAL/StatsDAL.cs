using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestBunifi.DAL
{
    public class StatsDAL
    {
        public (int inscrits, int nonInscrits) GetInscriptionStats(int anneeId)
        {
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();

                string sql = @"
            SELECT
              SUM(CASE WHEN i.id_inscription IS NOT NULL AND i.statut_inscription='INSCRIT' THEN 1 ELSE 0 END) AS inscrits,
              SUM(CASE WHEN i.id_inscription IS NULL OR i.statut_inscription!='INSCRIT' THEN 1 ELSE 0 END) AS nonInscrits
            FROM eleves e
            LEFT JOIN inscriptions i
              ON e.id_eleve = i.id_eleve AND i.id_annee = @annee";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@annee", anneeId);
                    using (var r = cmd.ExecuteReader())
                    {
                        r.Read();
                        return (
                            r.GetInt32("inscrits"),
                            r.GetInt32("nonInscrits")
                        );
                    }
                }
            }
        }

        public List<(string Classe, int Effectif)> GetEffectifParClasse(int anneeId)
        {
            var result = new List<(string, int)>();

            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();

                string sql = @"
        SELECT c.libelle, COUNT(i.id_inscription) AS total
        FROM classes c
        LEFT JOIN inscriptions i
          ON i.id_classe = c.id_classe
          AND i.id_annee = @annee
          AND i.statut_inscription='INSCRIT'
        GROUP BY c.id_classe";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@annee", anneeId);
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            result.Add((
                                r.GetString("libelle"),
                                r.GetInt32("total")
                            ));
                        }
                    }
                }
            }

            return result;
        }

        public int GetTotalEleves()
        {
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();

                string sql = "SELECT COUNT(*) FROM eleves";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public int GetTotalUsers()
        {
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();

                string sql = "SELECT COUNT(*) FROM users";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

    }
}
