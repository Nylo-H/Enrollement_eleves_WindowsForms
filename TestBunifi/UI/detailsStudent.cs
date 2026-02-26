using Microsoft.VisualBasic.ApplicationServices;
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
using TestBunifi.Model;

namespace TestBunifi.UI
{
    public partial class detailsStudent : Form
    {
        Eleve currentStudent;
        public detailsStudent(Eleve e)
        {
            InitializeComponent();
            currentStudent = e;
        }

        private void detailsStudent_Load(object sender, EventArgs e)
        {
            ChargerInformation();
        }

        private void ChargerInformation()
        {
            lblMatricule.Text = currentStudent.Matricule;
            lblNom.Text = currentStudent.Nom;
            lblPrenom.Text = currentStudent.Prenom;
            lblAdresse.Text = currentStudent.Adresse;
            lblSatutEnrolement.Text = currentStudent.StatutEnrolement;
            lblDateEnrolement.Text = currentStudent.DateEnrolement.ToString("dd/MM/yyyy");
            lblSexe.Text = currentStudent.Sexe;
            lblDateNaissance.Text = currentStudent.DateNaissance.ToString("dd/MM/yyyy");
            lblLieuNaissance.Text = currentStudent.LieuNaissance;
            lblNomTuteur.Text = currentStudent.NomTuteur;
            lblTelTuteur.Text = currentStudent.TelephoneTuteur;

            if(currentStudent.StatutEnrolement == "Valide")
            {
                lblSatutEnrolement.ForeColor = Color.Green;
            }
            else if(currentStudent.StatutEnrolement == "En attente")
            {
                lblSatutEnrolement.ForeColor = Color.Yellow;
            }else
            {
                lblSatutEnrolement.ForeColor = Color.Red;
            }


            if (!string.IsNullOrEmpty(currentStudent.PhotoPath) && File.Exists(currentStudent.PhotoPath))
            {
                using (var fs = new FileStream(currentStudent.PhotoPath, FileMode.Open, FileAccess.Read))
                {
                    picturePhoto.Image = Image.FromStream(fs);
                }
            }
            else
            {
                picturePhoto.Image = null;
            }
        }

      

        private void btnClose_Click_1(object sender, EventArgs e)
        {
            Close();
        }
    }
}
