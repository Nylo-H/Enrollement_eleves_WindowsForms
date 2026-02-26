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
    public partial class EleveControl : UserControl
    {
        private StudentBLL eleveService = new StudentBLL();
        private List<Eleve> allEleves;
        private BindingSource elevesBindingSource = new BindingSource();
        private Eleve selectedEleve;
        private string selectedPhotoPath;
        public EleveControl()
        {
            InitializeComponent();
            Dock = DockStyle.Fill;
        }

        private void EleveControl_Load(object sender, EventArgs e)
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

            dgvEleves.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "StatutInscription",
                HeaderText = "Statut Inscription"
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
        private void LoadEleves()
        {
            allEleves = eleveService.GetAllEleves();
            var inscriptionBLL = new InscriptionBLL();
            foreach (var e in allEleves)
            {
                // On récupère l'état de l'inscription pour chaque élève
                var insc = inscriptionBLL.GetEtatInscription(e.Id);
                e.StatutInscription = insc != null ? insc.StatutInscription : "NON INSCRIT";
                e.ClasseLibelle = insc != null ? insc.ClasseLibelle : "-";
            }
            elevesBindingSource.DataSource = allEleves;
            dgvEleves.DataSource = elevesBindingSource;
        }

        private void dgvEleves_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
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

        private void dgvEleves_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0) return;

                var eleve = dgvEleves.Rows[e.RowIndex].DataBoundItem as Eleve;
                if (eleve == null) return;

                using (var f = new CarteScolaireForm(eleve.Id))
                {
                    f.ShowDialog();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de l'ouverture de la carte scolaire : " + ex.Message,
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
               
                return;
            }
           
        }

        private void dgvEleves_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            selectedEleve = dgvEleves.Rows[e.RowIndex].DataBoundItem as Eleve;
            if (selectedEleve == null) return;

            // 🔹 Activer ou désactiver les boutons selon le statut
            btnExclure.Enabled = selectedEleve.StatutEnrolement != "Refuse";
            btnRehabiliter.Enabled = selectedEleve.StatutEnrolement == "Refuse";
        }

        private void btnExclure_Click(object sender, EventArgs e)
        {
            if (selectedEleve == null) return;

            if (MessageBox.Show($"Exclure {selectedEleve.Nom} ?", "Confirmation",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                // Mettre à jour le statut
                eleveService.RefuserEleve(selectedEleve.Id);

                // Rafraîchir le DataGridView
                LoadEleves();
            }
        }

        private void btnRehabiliter_Click(object sender, EventArgs e)
        {
            if (selectedEleve == null) return;

            if (MessageBox.Show($"Rehabiliter {selectedEleve.Nom} ?", "Confirmation",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                // Mettre à jour le statut
                eleveService.RehabiliterEleve(selectedEleve.Id);

                // Rafraîchir le DataGridView
                LoadEleves();
            }
        }

        private void ApplyFilters()
        {
            IEnumerable<Eleve> query = allEleves;

            if (!string.IsNullOrWhiteSpace(txtMatricule.Text))
            {
                string v = txtMatricule.Text.ToLower();

                query = query.Where(e =>
                    e.Matricule.ToLower().Contains(v) ||
                    e.Nom.ToLower().Contains(v)
                );
            }

            elevesBindingSource.DataSource = query.ToList();
        }

        private void txtMatricule_TextChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }
    }
}
