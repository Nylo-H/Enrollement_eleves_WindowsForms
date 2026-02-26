using Bunifu.UI.WinForms;
using Bunifu.UI.WinForms.BunifuButton;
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
    public partial class AdminForm : Form
    {
        private User currentUser;
        public AdminForm(User u)
        {
            InitializeComponent();
            currentUser = u;    
            ApplyRolePermissions();
        }
        private void ApplyRolePermissions()
        {
            if (currentUser.Role == "Admin")
            {
            }
            else if (currentUser.Role == "Proviseur")
            {
                btnUsers.Visible = false;
            }
            else if (currentUser.Role == "Intendant")
            {
                btnRapports.Visible = false;
                btnUsers.Visible = false;
                btnClasses.Visible = false;
                btnEleve.Visible = false;
            }
        }


        private BunifuButton2 currentButton = null;

        private void LoadUserControl(UserControl userControl)
        {
            panelEnrollement.Controls.Clear();
            panelEnrollement.Controls.Add(userControl);
        }

        private void ActiveButton(BunifuButton2 btn)
        {

            //if (currentButton != null)
            //{
            //    currentButton.BackColor = Color.FromArgb(45, 45, 48);
            //    currentButton.ForeColor = Color.White;
            //}

            //currentButton = btn;
            //currentButton.BackColor = Color.DodgerBlue;
            //currentButton.ForeColor = Color.White;

            //methode IA

            //if (currentButton != null)
            //{
            //    // Réinitialiser l'ancien bouton
            //    currentButton.OnIdleState.FillColor = this.BackColor;
            //    currentButton.OnIdleState.ForeColor = Color.White;
            //}

            //currentButton = btn;

            //// Couleur du bouton actif
            //currentButton.OnIdleState.FillColor = Color.DodgerBlue;
            //currentButton.OnIdleState.ForeColor = Color.White;

            //// Bonus : personnaliser les états pour une meilleure expérience
            //currentButton.onHoverState.FillColor = Color.RoyalBlue;
            //currentButton.onHoverState.ForeColor = Color.White;

            //currentButton.OnPressedState.FillColor = Color.MidnightBlue;
            //currentButton.OnPressedState.ForeColor = Color.White;


            if (currentButton != null)
            {
                // On remet l'ancien bouton en mode discret (transparent)
                currentButton.OnIdleState.FillColor = Color.Transparent;
                currentButton.OnIdleState.ForeColor = Color.FromArgb(200, 255, 255, 255); // Blanc légèrement estompé
                currentButton.OnIdleState.BorderThickness = 0;
            }

            currentButton = btn;

            // État Actif : On utilise un bleu contrasté ou un blanc plein
            currentButton.OnIdleState.FillColor = Color.DodgerBlue;
            currentButton.OnIdleState.ForeColor = Color.White;

            // Animation de bordure pour marquer la sélection
            currentButton.OnIdleState.BorderColor = Color.White;
            currentButton.OnIdleState.BorderThickness = 1;

            // Hover : Uniquement un changement de luminosité
            currentButton.onHoverState.FillColor = Color.FromArgb(80, 30, 144, 255); // DodgerBlue avec transparence
            currentButton.onHoverState.BorderColor = Color.White;




        }

        private void btnEleve_Click(object sender, EventArgs e)
        {
            ActiveButton(btnEnrolement);
            LoadUserControl(new EleveUSerControl());
        }

        private void btnUsers_Click(object sender, EventArgs e)
        {
            ActiveButton(btnUsers);
            LoadUserControl(new UsersUserControl());
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Voulez-vous vraiment quitter cette page et revenir à l'écran de connexion ?",
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                // Fermer le formulaire actuel
                this.Hide();

                // Ouvrir le LoginForm
                LoginForm loginForm = new LoginForm();
                loginForm.Show();
            }

        }

        private void AdminForm_Load(object sender, EventArgs e)
        {
            lblBienvenue.Text = $"Bienvenue {currentUser.Nom}";

            if (!string.IsNullOrEmpty(currentUser.PhotoPath) && File.Exists(currentUser.PhotoPath))
            {
                pictureBienvenue.Image = Image.FromFile(currentUser.PhotoPath);
                pictureBienvenue.SizeMode = PictureBoxSizeMode.StretchImage;
            }
            else
            {
                // Image par défaut si pas de photo
                pictureBienvenue.Image = Properties.Resources.icons8_user_480px;
            }


        }

        private void btnInscription_Click(object sender, EventArgs e)
        {
            ActiveButton(btnInscription);
            LoadUserControl(new InscriptionControl());
        }

        private void btnClasses_Click(object sender, EventArgs e)
        {
            ActiveButton(btnClasses);
            LoadUserControl(new ClassControl());
        }

        private void btnRapports_Click(object sender, EventArgs e)
        {
            ActiveButton(btnRapports);
            LoadUserControl(new DashBoardControl());
        }

        private void btnEleve_Click_1(object sender, EventArgs e)
        {
            ActiveButton(btnEleve);
            LoadUserControl(new EleveControl());
        }

        private void pictureBienvenue_Click(object sender, EventArgs e)
        {

        }
    }
}
