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
    public partial class InscriptionControl : UserControl
    {
        private StudentBLL eleveService = new StudentBLL();
        private ClasseBLL classeService = new ClasseBLL();
        private InscriptionBLL inscriptionService = new InscriptionBLL();

        private List<Eleve> allEleves;
        private BindingSource elevesBindingSource = new BindingSource();
        private Eleve selectedEleve;


        public InscriptionControl()
        {
            InitializeComponent();
            Dock = DockStyle.Fill;
        }

        private void LoadAnneeActive()
        {
          
            try
            {
                var annee = new AnneeScolaireBLL().GetAnneeActive();
                lblAnneScolaire.Text = $"Année scolaire : {annee.Libelle}";
            }
            catch
            {
                MessageBox.Show("Aucune année scolaire active");
            }
        

    }

        private void InscriptionControl_Load(object sender, EventArgs e)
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
                HeaderText = "Classe",
                DataPropertyName = "ClasseLibelle"
            });

            dgvEleves.Columns.Add(new DataGridViewImageColumn
            {
                Name = "Photo",
                HeaderText = "Photo",
                ImageLayout = DataGridViewImageCellLayout.Zoom
            });
            dgvEleves.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "StatutInscription",
                HeaderText = "Inscription"
            });

            dgvEleves.RowTemplate.Height = 35;
            dgvEleves.ColumnHeadersVisible = true;

            LoadAnneeActive();
            LoadEleves();
        }

        private void LoadEleves()
        {
            allEleves = eleveService.GetAllEleves();
            foreach (var e in allEleves)
            {
                var insc = inscriptionService.GetEtatInscription(e.Id);
                if (insc == null)
                {
                    e.StatutInscription = "NON INSCRIT";
                    e.ClasseLibelle = "-";
                }
                else
                {
                    e.StatutInscription = "INSCRIT";
                    e.ClasseLibelle = insc.ClasseLibelle;
                }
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

        private void dgvEleves_CellClick(object sender, DataGridViewCellEventArgs e)
        {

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

            elevesBindingSource.DataSource = query.ToList();
        }

        private void txtClasse_TextChange(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void txtMatricule_TextChange(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void dgvEleves_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var eleve = dgvEleves.Rows[e.RowIndex].DataBoundItem as Eleve;
            if (eleve == null) return;

            using (var f = new InscriptionEleve(eleve))
            {
                if (f.ShowDialog() == DialogResult.OK)
                    LoadEleves(); // refresh statuts
            }
        }
    }
}
