using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestBunifi.Model;

namespace TestBunifi.DAL
{
    public class InscriptionDAL
    {
        public bool EleveDejaInscrit(int eleveId, int anneeId)
        {
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();

                string sql = @"SELECT COUNT(*)
                           FROM inscriptions
                           WHERE id_eleve = @eleve
                           AND id_annee = @annee";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@eleve", eleveId);
                    cmd.Parameters.AddWithValue("@annee", anneeId);

                    return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                }
            }
        }

        public int GetNombreInscritsClasse(int classeId, int anneeId)
        {
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();

                string sql = @"SELECT COUNT(*)
                           FROM inscriptions
                           WHERE id_classe = @classe
                           AND id_annee = @annee";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@classe", classeId);
                    cmd.Parameters.AddWithValue("@annee", anneeId);

                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public void Insert(int eleveId, int classeId, int anneeId)
        {
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();

                string sql = @"
            INSERT INTO inscriptions
            (id_eleve, id_classe, id_annee, date_inscription, statut_inscription)
            VALUES (@e, @c, @a, NOW(), 'INSCRIT')";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@e", eleveId);
                    cmd.Parameters.AddWithValue("@c", classeId);
                    cmd.Parameters.AddWithValue("@a", anneeId);

                    cmd.ExecuteNonQuery();
                }
            }
        }


        public void UpdateClasse(int inscriptionId, int newClasseId)
        {
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();

                string sql = @"
            UPDATE inscriptions
            SET id_classe = @classe
            WHERE id_inscription = @id";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@classe", newClasseId);
                    cmd.Parameters.AddWithValue("@id", inscriptionId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Annuler(int inscriptionId)
        {
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();

                string sql = @"
            UPDATE inscriptions
            SET statut_inscription = 'ANNULE'
            WHERE id_inscription = @id";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", inscriptionId);
                    cmd.ExecuteNonQuery();
                }
            }
        }


        public Inscription GetById(int id)
        {
            Inscription inscription = null;

            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();

                string sql = @"SELECT id_inscription, id_eleve, id_classe, id_annee, date_inscription, statut_inscription
                       FROM inscriptions
                       WHERE id_inscription = @id";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            inscription = new Inscription
                            {
                                Id = reader.GetInt32("id_inscription"),
                                EleveId = reader.GetInt32("id_eleve"),
                                ClasseId = reader.GetInt32("id_classe"),
                                AnneeId = reader.GetInt32("id_annee"),
                                DateInscription = reader.GetDateTime("date_inscription"),
                                StatutInscription = reader.GetString("statut_inscription")
                            };
                        }
                    }
                }
            }

            return inscription;
        }

        public Inscription GetInscriptionActive(int eleveId, int anneeId)
        {
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();

                string sql = @"
            SELECT i.id_inscription, i.id_eleve, i.id_classe, i.id_annee,
                   i.date_inscription, i.statut_inscription,
                   c.libelle AS ClasseLibelle,
                   a.libelle AS AnneeLibelle
            FROM inscriptions i
            JOIN classes c ON c.id_classe = i.id_classe
            JOIN annees_scolaires a ON a.id_annee = i.id_annee
            WHERE i.id_eleve = @eleve
              AND i.id_annee = @annee
              AND i.statut_inscription = 'INSCRIT'
            LIMIT 1";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@eleve", eleveId);
                    cmd.Parameters.AddWithValue("@annee", anneeId);

                    using (var r = cmd.ExecuteReader())
                    {
                        if (!r.Read()) return null;

                        return new Inscription
                        {
                            Id = r.GetInt32("id_inscription"),
                            EleveId = r.GetInt32("id_eleve"),
                            ClasseId = r.GetInt32("id_classe"),
                            AnneeId = r.GetInt32("id_annee"),
                            DateInscription = r.GetDateTime("date_inscription"),
                            StatutInscription = r.GetString("statut_inscription"),
                            ClasseLibelle = r.GetString("ClasseLibelle"),
                            AnneeLibelle = r.GetString("AnneeLibelle")
                        };
                    }
                }
            }
        }

        public void ReactiverInscription(int inscriptionId, int classeId)
        {
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();

                string sql = @"
        UPDATE inscriptions
        SET id_classe = @classe,
            statut_inscription = 'INSCRIT',
            date_inscription = NOW()
        WHERE id_inscription = @id";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@classe", classeId);
                    cmd.Parameters.AddWithValue("@id", inscriptionId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public Inscription GetInscriptionHistorique(int eleveId, int anneeId)
        {
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();

                string sql = @"
        SELECT id_inscription, id_eleve, id_classe, id_annee,
               date_inscription, statut_inscription
        FROM inscriptions
        WHERE id_eleve = @eleve
          AND id_annee = @annee
        LIMIT 1";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@eleve", eleveId);
                    cmd.Parameters.AddWithValue("@annee", anneeId);

                    using (var r = cmd.ExecuteReader())
                    {
                        if (!r.Read()) return null;

                        return new Inscription
                        {
                            Id = r.GetInt32("id_inscription"),
                            EleveId = r.GetInt32("id_eleve"),
                            ClasseId = r.GetInt32("id_classe"),
                            AnneeId = r.GetInt32("id_annee"),
                            DateInscription = r.GetDateTime("date_inscription"),
                            StatutInscription = r.GetString("statut_inscription")
                        };
                    }
                }
            }
        }

        public void AnnulerInscriptionEleve(int eleveId, int anneeId)
        {
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();

                string sql = @"UPDATE inscriptions
                       SET statut_inscription = 'ANNULE'
                       WHERE id_eleve = @eleve
                         AND id_annee = @annee";

                using (var cmd = new MySqlCommand(sql, conn))
                {

                    cmd.Parameters.AddWithValue("@eleve", eleveId);
                    cmd.Parameters.AddWithValue("@annee", anneeId);
                    cmd.ExecuteNonQuery();
                }

            }
        }

        public bool EleveAUneInscription(int eleveId)
        {
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();

                string sql = @"SELECT COUNT(*) 
                       FROM inscriptions 
                       WHERE id_eleve = @id";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", eleveId);
                    return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                }
            }
        }




    }
}
