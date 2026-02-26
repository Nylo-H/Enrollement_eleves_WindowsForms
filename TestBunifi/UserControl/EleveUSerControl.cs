using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TestBunifi.BLL;
using TestBunifi.Model;
using TestBunifi.UI;

namespace TestBunifi
{
    public partial class EleveUSerControl : UserControl
    {
        private StudentBLL eleveService = new StudentBLL();
        private List<Eleve> allEleves;
        private BindingSource elevesBindingSource = new BindingSource();
        private Eleve selectedEleve;
        private string selectedPhotoPath;

        public EleveUSerControl()
        {
            InitializeComponent();
            Dock = DockStyle.Fill;
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
           



            string nom = txtNom.Text.Trim();
            string prenom = txtPrenom.Text.Trim();
            string sexe = cmbSexe.SelectedItem?.ToString();
            DateTime dateNaissance = dtpDateNaissance.Value;
            string lieuNaissance = txtLieuNaissance.Text.Trim();
            string adresse = txtAdresse.Text.Trim();
            //J'ai retiré le trim dans nom Tuteur
            string nomTuteur = txtNomTuteur.Text;
            string telephoneTuteur = txtTelephoneTuteur.Text.Trim();

            if (string.IsNullOrWhiteSpace(nom) ||
                string.IsNullOrWhiteSpace(prenom) ||
                string.IsNullOrWhiteSpace(lieuNaissance) || 
                string.IsNullOrWhiteSpace(adresse) || 
                string.IsNullOrWhiteSpace(nomTuteur) || 
                string.IsNullOrWhiteSpace(telephoneTuteur))
            {
                MessageBox.Show("Veuillez remplir tous les champs obligatoires.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else if(dateNaissance.Date >= DateTime.Now.Date)
            {
                MessageBox.Show("La date de naissance est invalide.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
             {
                        try
                        {
                            eleveService.AddEleve(new Eleve
                            {
                                Nom = nom,
                                Prenom = prenom,
                                Sexe = sexe,
                                DateNaissance = dateNaissance,
                                LieuNaissance = lieuNaissance,
                                Adresse = adresse,
                                NomTuteur = nomTuteur,
                                TelephoneTuteur = telephoneTuteur,
                                PhotoPath = SaveStudentPhoto(selectedPhotoPath),
                                DateEnrolement = DateTime.Now,
                                StatutEnrolement = "Valide"
                            });

                            MessageBox.Show("Élève ajouté avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ClearForm();
                            LoadEleves();

                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Erreur lors de l'ajout de l'élève : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }


        }

        private string SaveStudentPhoto(string sourceFile)
        {
            if (string.IsNullOrWhiteSpace(sourceFile))
                return null;

            string dir = Path.Combine(Application.StartupPath, "Photos/students/");

            if (!Directory.Exists(dir))
                Directory.CreateDirectory(dir);

            string fileName = Guid.NewGuid() + Path.GetExtension(sourceFile);
            string destPath = Path.Combine(dir, fileName);

            File.Copy(sourceFile, destPath, true);
            return destPath; // chemin final (DB)
        }

        private void LoadEleves()
        {
            allEleves = eleveService.GetAllEleves();
            elevesBindingSource.DataSource = allEleves;
            dgvEleves.DataSource = elevesBindingSource;
        }

        private void ClearForm()
        {
            txtNom.Clear();
            txtMatricule.Clear();
            txtPrenom.Clear();
            cmbSexe.SelectedIndex = -1;
            dtpDateNaissance.Value = DateTime.Now;
            txtLieuNaissance.Clear();
            txtAdresse.Clear();
            txtNomTuteur.Clear();
            txtTelephoneTuteur.Clear();
            picturePhotoEleve.Image = null;
            selectedPhotoPath = null;
        }

        private void EleveUSerControl_Load(object sender, EventArgs e)
        {
            dgvEleves.AutoGenerateColumns = false;
            dgvEleves.Columns.Clear();

            dgvEleves.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Matricule",
                HeaderText = "Matricule"
            });

            dgvEleves.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Nom",
                HeaderText = "Nom"
            });

            dgvEleves.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Prenom",
                HeaderText = "Prénom"
            });

            dgvEleves.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Sexe",
                HeaderText = "Sexe"
            });

            dgvEleves.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "StatutEnrolement",
                HeaderText = "Statut"
            });

            dgvEleves.Columns.Add(new DataGridViewImageColumn
            {
                Name = "Photo",
                HeaderText = "Photo",
                ImageLayout = DataGridViewImageCellLayout.Zoom
            });

            dgvEleves.RowTemplate.Height = 35;
            dgvEleves.ColumnHeadersVisible = true;

            LoadEleves();
        }

        private void LoadEleveToForm(Eleve e)
        {
            txtMatricule.Text = e.Matricule;
            txtNom.Text = e.Nom;
            txtPrenom.Text = e.Prenom;
            cmbSexe.SelectedItem = e.Sexe;
            dtpDateNaissance.Value = e.DateNaissance;
            txtLieuNaissance.Text = e.LieuNaissance;
            txtAdresse.Text = e.Adresse;
            txtNomTuteur.Text = e.NomTuteur;
            txtTelephoneTuteur.Text = e.TelephoneTuteur;

            if (!string.IsNullOrEmpty(e.PhotoPath) && File.Exists(e.PhotoPath))
            {
                using (var fs = new FileStream(e.PhotoPath, FileMode.Open, FileAccess.Read))
                {
                    picturePhotoEleve.Image = Image.FromStream(fs);
                }
            }
            else
            {
                picturePhotoEleve.Image = null;
            }
        }
        private void ApplyFilters()
        {
            IEnumerable<Eleve> query = allEleves;

            if (!string.IsNullOrWhiteSpace(txtMatricule.Text))
            {
                string v = txtMatricule.Text.ToLower();
                query = query.Where(e => e.Matricule.ToLower().Contains(v));
            }

            if (!string.IsNullOrWhiteSpace(txtNom.Text))
            {
                string v = txtNom.Text.ToLower();
                query = query.Where(e => e.Nom.ToLower().Contains(v));
            }
            if (!string.IsNullOrWhiteSpace(txtNomTuteur.Text))
            {
                string v = txtNomTuteur.Text.ToLower();
                query = query.Where(e => e.NomTuteur.ToLower().Contains(v));
            }
            if (!string.IsNullOrWhiteSpace(txtAdresse.Text))
            {
                string v = txtAdresse.Text.ToLower();
                query = query.Where(e => e.Adresse.ToLower().Contains(v));
            }
            if (!string.IsNullOrWhiteSpace(txtLieuNaissance.Text))
            {
                string v = txtLieuNaissance.Text.ToLower();
                query = query.Where(e => e.LieuNaissance.ToLower().Contains(v));
            }

            if (!string.IsNullOrWhiteSpace(txtPrenom.Text))
            {
                string v = txtPrenom.Text.ToLower();
                query = query.Where(e => e.Prenom.ToLower().Contains(v));
            }

            if (cmbSexe.SelectedIndex != -1)
            {
                string sexe = cmbSexe.SelectedItem.ToString();
                query = query.Where(e => e.Sexe == sexe);
            }
            elevesBindingSource.DataSource = query.ToList();
        }

        private void txtNom_TextChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void txtPrenom_TextChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void btnAddPhoto_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Images (*.jpg;*.png)|*.jpg;*.png";
                ofd.Title = "Choisir une photo";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    selectedPhotoPath = ofd.FileName;
                    picturePhotoEleve.Image = Image.FromFile(selectedPhotoPath);
                }

            }
        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            ClearForm();
            ApplyFilters();
            selectedEleve = null;
        }

        private void txtNomTuteur_TextChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            if (selectedEleve == null)
            {
                MessageBox.Show("Veuillez sélectionner un élève");
                return;
            }

            try
            {
                // Gestion photo
                string finalPhotoPath = selectedEleve.PhotoPath;

                if (!string.IsNullOrWhiteSpace(selectedPhotoPath))
                {
                    finalPhotoPath = SaveStudentPhoto(selectedPhotoPath);

                    // supprimer ancienne photo
                    if (!string.IsNullOrEmpty(selectedEleve.PhotoPath) &&
                        File.Exists(selectedEleve.PhotoPath))
                    {
                        File.Delete(selectedEleve.PhotoPath);
                    }
                }

                selectedEleve.Matricule = txtMatricule.Text.Trim();
                selectedEleve.Nom = txtNom.Text.Trim();
                selectedEleve.Prenom = txtPrenom.Text.Trim();
                selectedEleve.Sexe = cmbSexe.SelectedItem.ToString();
                selectedEleve.DateNaissance = dtpDateNaissance.Value;
                selectedEleve.LieuNaissance = txtLieuNaissance.Text;
                selectedEleve.Adresse = txtAdresse.Text;
                selectedEleve.NomTuteur = txtNomTuteur.Text;
                selectedEleve.TelephoneTuteur = txtTelephoneTuteur.Text;
                selectedEleve.PhotoPath = finalPhotoPath;

                eleveService.UpdateEleve(selectedEleve);

                MessageBox.Show("Élève modifié avec succès");
                LoadEleves();
                ClearForm();
                selectedEleve = null;
            }
            catch(Exception ex)
            {
                MessageBox.Show("Erreur lors de la modification" + ex.Message);
            }
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            if (selectedEleve == null)
            {
                MessageBox.Show("Veuillez sélectionner un élève");
                return;
            }

            var confirm = MessageBox.Show(
                "Voulez-vous vraiment supprimer cet élève ?",
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                eleveService.SupprimerEleve(selectedEleve.Id);

                // Supprimer la photo du disque
                if (!string.IsNullOrEmpty(selectedEleve.PhotoPath) &&
                    File.Exists(selectedEleve.PhotoPath))
                {
                    File.Delete(selectedEleve.PhotoPath);
                }

                MessageBox.Show("Élève supprimé");

                ClearForm();
                selectedEleve = null;
                LoadEleves();
            }
            catch(Exception ex)
            {
                if (ex.Message == "ELEVE_REFUSE_PAS_SUPPRIME")
                {
                    MessageBox.Show(
                        "L'élève a déjà été inscrit.\nIl a été REFUSÉ mais conservé pour l'historique.",
                        "Suppression interdite",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Erreur lors de la suppression" + ex.Message);
                }
            }
        }

        private void cmbSexe_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void dgvEleves_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            selectedEleve = dgvEleves.Rows[e.RowIndex].DataBoundItem as Eleve;
            if (selectedEleve == null) return;

            LoadEleveToForm(selectedEleve);
        }

        private void dgvEleves_CellFormatting_1(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvEleves.Columns[e.ColumnIndex].Name != "Photo") return;

            // Défense contre l'incohérence transitoire
            if (e.RowIndex >= elevesBindingSource.Count)
            {
                e.Value = null;
                return;
            }

            var eleve = elevesBindingSource[e.RowIndex] as Eleve;
            if (eleve == null)
            {
                e.Value = null;
                return;
            }

            if (!string.IsNullOrEmpty(eleve.PhotoPath) && File.Exists(eleve.PhotoPath))
            {
                using (var fs = new FileStream(eleve.PhotoPath, FileMode.Open, FileAccess.Read))
                using (var img = Image.FromStream(fs))
                {
                    e.Value = (Image)img.Clone(); // clone pour éviter verrouillage du fichier
                }
                e.FormattingApplied = true;
            }
            else
            {
                e.Value = null;
            }
        }

        private void txtMatricule_TextChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void txtLieuNaissance_TextChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void txtAdresse_TextChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void txtTelephoneTuteur_TextChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void dgvEleves_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            selectedEleve = dgvEleves.Rows[e.RowIndex].DataBoundItem as Eleve;
            if (selectedEleve == null) return;

            detailsStudent a = new detailsStudent(selectedEleve);
            a.Show();
        }
    }
}
