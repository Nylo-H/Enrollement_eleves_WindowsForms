using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TestBunifi.BLL;
using TestBunifi.Model;

namespace TestBunifi
{
    public partial class ClassControl : UserControl
    {   
        ClasseBLL classeService = new ClasseBLL();
        private BindingSource classesBindingSource = new BindingSource();
        private List<Classe> allClasses;
        private Classe selectedClasse;

        public ClassControl()
        {
            InitializeComponent();
            Dock = DockStyle.Fill;
        }

        private void guna2TextBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void guna2ShadowPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {   
            string libelle = txtLibelle.Text;
            string niveau = cmbNiveau.SelectedItem.ToString();
            int capacite = int.Parse(txtCapacite.Text);

            if (string.IsNullOrEmpty(libelle) || string.IsNullOrEmpty(niveau) || capacite <= 0)
            {
                MessageBox.Show("Veuillez remplir tous les champs.", "Champs manquants", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else
            {
                classeService.AjouterClasse(new Model.Classe
                {
                    Libelle = libelle,
                    Niveau = niveau,
                    Capacite = capacite
                });
                MessageBox.Show("Classe ajoutée avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                LoadClasses();
            }
        }

        private void ClassControl_Load(object sender, EventArgs e)
        {
            dgvClasses.AutoGenerateColumns = false;
            dgvClasses.Columns.Clear();
            dgvClasses.Font = new Font("Constantia", 10);
            dgvClasses.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "LIbelle",
                HeaderText = "Libelle"
            });

            dgvClasses.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Niveau",
                HeaderText = "Niveau"
            });

            dgvClasses.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Capacite",
                HeaderText = "Capacite"
            });

            dgvClasses.RowTemplate.Height = 35;
            dgvClasses.ColumnHeadersVisible = true;
            LoadClasses();
        }

        private void LoadClasses()
        {
            allClasses = classeService.GetAllClasses();
            classesBindingSource.DataSource = allClasses;
            dgvClasses.DataSource = classesBindingSource;
        }

        private void ClearForm()
        {
            txtCapacite.Clear();
            txtLibelle.Clear();
            cmbNiveau.SelectedIndex = -1;
        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            ClearForm();
            selectedClasse = null;
        }

        private void LoadClassToForm(Classe classe)
        {
            if (classe != null)
            {
                txtLibelle.Text = classe.Libelle;
                cmbNiveau.SelectedItem = classe.Niveau;
                txtCapacite.Text = classe.Capacite.ToString();
            }
        }

        private void dgvClasses_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if(e.RowIndex < 0) return;
            selectedClasse = dgvClasses.Rows[e.RowIndex].DataBoundItem as Classe;
            if (selectedClasse == null) return;
            LoadClassToForm(selectedClasse);
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            
            if (selectedClasse == null)
            {
                MessageBox.Show("Veuillez sélectionner une classe à supprimer.", "Aucune classe sélectionnée", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var confirm = MessageBox.Show(
                "Voulez-vous vraiment supprimer cette classe ?",
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes)
                return;
            try
            {
                classeService.SupprimerClasse(selectedClasse.Id);
                MessageBox.Show("Classe supprimée avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadClasses();
                ClearForm();
                selectedClasse = null;

            }
            catch (Exception ex)
            {   
                if(ex.Message == "ID_INVALIDE") {
                    
                    MessageBox.Show("L'identifiant de la classe est invalide.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                MessageBox.Show("Erreur lors de la suppression : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            if (selectedClasse == null) { 
                MessageBox.Show("Veuillez sélectionner une classe à modifier.", "Aucune classe sélectionnée", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; 
            }
            try
            {
                string libelle = txtLibelle.Text;
                string niveau = cmbNiveau.SelectedItem.ToString();
                int capacite = int.Parse(txtCapacite.Text);
                if (string.IsNullOrWhiteSpace(txtCapacite.Text) || string.IsNullOrWhiteSpace(txtLibelle.Text) || capacite <= 0)
                {
                    MessageBox.Show("Veuillez Bien Remplir tout les champs.", "Champs manquants ou mal remplit", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                else
                {
                    selectedClasse.Libelle = libelle;
                    selectedClasse.Niveau = niveau;
                    selectedClasse.Capacite = capacite;
                    classeService.ModifierClasse(selectedClasse);
                    MessageBox.Show("Classe Modifiée avec Succès");
                    ClearForm();
                    selectedClasse = null;
                    LoadClasses();
                }
            }
            catch (Exception ex) { 
                MessageBox.Show("Erreur lors de la modification : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void ApplyFilters() {
            IEnumerable<Classe> query = allClasses;

            if (!string.IsNullOrWhiteSpace(txtLibelle.Text))
            {
                string v = txtLibelle.Text.ToLower();
                query = query.Where(e => e.Libelle.ToLower().Contains(v));
            }
            if (!string.IsNullOrWhiteSpace(txtCapacite.Text))
            {
                string v = txtCapacite.Text.ToLower();
                query = query.Where(e => e.Capacite.ToString().ToLower().Contains(v));
            }

            if (cmbNiveau.SelectedIndex != -1)
            {
                string sexe = cmbNiveau.SelectedItem.ToString();
                query = query.Where(e => e.Niveau == sexe);
            }
            classesBindingSource.DataSource = query.ToList();
        }

        private void txtLibelle_TextChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void txtCapacite_Paint(object sender, PaintEventArgs e)
        {
            ApplyFilters();
        }

        private void cmbNiveau_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }
    }
}
