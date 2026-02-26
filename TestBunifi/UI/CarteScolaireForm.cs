using Bunifu.UI.WinForms;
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

namespace TestBunifi.UI
{
    public partial class CarteScolaireForm : Form
    {
        private readonly int eleveId;
        private readonly CarteScolaireBLL bll = new CarteScolaireBLL();
        private CarteScolaireView data;

        public CarteScolaireForm(int eleveId)
        {
            InitializeComponent();
            this.eleveId = eleveId;
          
        }

      

        private void LoadPreview()
        {
            try
            {
                lblNom.Text = data.NomComplet;
                lblMatricule.Text = data.Matricule;
                lblClasse.Text = data.Classe;
                lblAnnee.Text = data.Annee;

                if (File.Exists(data.PhotoPath))
                    pictureEleve.Image = Image.FromFile(data.PhotoPath);

                if (File.Exists(data.LogoEcolePath))
                    pictureLogo.Image = Image.FromFile(data.LogoEcolePath);

                pnlFond.BackColor = ColorTranslator.FromHtml(data.CouleurFondHex);

                pictureQR.Image = QRCodeHelper.Generate(data.Matricule);
            }
            catch(Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement de l'aperçu : " + ex.Message);
                return;
            }
          
        }

       

        private void btnImprimer_Click_1(object sender, EventArgs e)
        {
            var service = new CarteScolairePdfService();
            string path = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                $"Carte_{data.Matricule}.pdf");

            service.Generate(data, path);

            MessageBox.Show("Carte générée");
            System.Diagnostics.Process.Start(path);
        }

        private void CarteScolaireForm_Load(object sender, EventArgs e)
        {
            try
            {
                data = bll.GetCarte(eleveId);
                LoadPreview();

            }
            catch(Exception ex)
            {
                if (ex.Message == "ELEVE_NON_INSCRIT")
                {
                    MessageBox.Show("L'élève n'est pas inscrit pour l'année scolaire en cours. La carte scolaire ne peut pas être générée.");
                    Close();

                }
                else
                {
                    MessageBox.Show("Erreur lors du chargement de la carte scolaire : " + ex.Message);
                }
            }
           
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
