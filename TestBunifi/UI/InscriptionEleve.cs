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
using TestBunifi.DAL;
using TestBunifi.Model;

namespace TestBunifi.UI
{
    public partial class InscriptionEleve : Form
    {
        private readonly Eleve eleve;
        private Inscription inscription;
        private readonly InscriptionBLL inscriptionBLL = new InscriptionBLL();
        private readonly ClasseBLL classeBLL = new ClasseBLL();
        private List<ClasseView> allClasses;
        public InscriptionEleve(Eleve e)
        {
            InitializeComponent();
            eleve = e;

        }

        

        private void LoadClasses()
        {
            allClasses = classeBLL.GetClassesFiltrees(null);

            cmbClasse.DataSource = allClasses;
            cmbClasse.DisplayMember = "Display";
            cmbClasse.ValueMember = "Id";
        }


        private void InscriptionEleve_Load(object sender, EventArgs e)
        {
            lblMatricule.Text = eleve.Matricule;
            lblNom.Text = eleve.Nom;
            lblPrenom.Text = eleve.Prenom;

            if (!string.IsNullOrEmpty(eleve.PhotoPath) && File.Exists(eleve.PhotoPath))
                pictureEleve.Image = Image.FromFile(eleve.PhotoPath);

            cmbClasse.DataSource = classeBLL.GetAllClasses();
            cmbClasse.DisplayMember = "Libelle";
            cmbClasse.ValueMember = "Id";

            inscription = inscriptionBLL.GetEtatInscription(eleve.Id);

            if (inscription == null)
            {
                lblStatut.Text = "NON INSCRIT";
                btnModifier.Enabled = false;
                btnAnnuler.Enabled = false;
                lblClasse.Text = lblStatut.Text;
            }
            else
            {
                lblStatut.Text = "INSCRIT";
                cmbClasse.SelectedValue = inscription.ClasseId;
                lblClasse.Text = eleve.ClasseLibelle;
                btnInscription.Enabled = false;
            }

            LoadClasses();
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            inscriptionBLL.ChangerClasse(inscription.Id, (int)cmbClasse.SelectedValue);
            MessageBox.Show("Classe modifiée");
            DialogResult = DialogResult.OK;
        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Annuler l'inscription ?", "Confirmation",
       MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                inscriptionBLL.AnnulerInscription(inscription.Id);
                MessageBox.Show("Inscription annulée");
                DialogResult = DialogResult.OK;
            }
        }

        private void btnInscription_Click(object sender, EventArgs e)
        {

            if (cmbClasse.SelectedIndex == -1)
            {
                MessageBox.Show("Veuillez sélectionner une classe");
                return;
            }
            try
            {
                inscriptionBLL.Inscrire(eleve.Id, (int)cmbClasse.SelectedValue);
                MessageBox.Show("Inscription réussie");
                DialogResult = DialogResult.OK;

            }
            catch (Exception ex) { 
                if(ex.Message == "CLASSE_PLEINE")
                    MessageBox.Show("Cette classe est complète");
                else if(ex.Message == "ELEVE_REFUSE")
                    MessageBox.Show("Cet élève est refusé et ne peut pas s'inscrire");
                else
                    MessageBox.Show("Erreur : " + ex.Message);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

       

        private void txtTri_TextChanged(object sender, EventArgs e)
        {
            string filtre = txtTri.Text;

            var filtered = classeBLL.GetClassesFiltrees(filtre);

            cmbClasse.DataSource = filtered;
        }

        private void cmbClasse_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbClasse.SelectedItem is ClasseView c)
            {
                if (c.PlacesRestantes <= 0)
                {
                    MessageBox.Show("Cette classe est complète");
                    cmbClasse.SelectedIndex = -1;
                }
            }
        }
    }
}
