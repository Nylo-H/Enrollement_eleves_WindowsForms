using Microsoft.VisualBasic.ApplicationServices;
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
using TestBunifi.UI;

namespace TestBunifi
{
    public partial class LoginForm : Form
    {   
        UserBLL userService = new UserBLL();
        public LoginForm()
        {
            InitializeComponent();
        }

        private void bunifuTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {

        }

        private void gradientPanelLogin_Click(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
           string username = txtUsername.Text;
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password)) {
                MessageBox.Show("Tu n'as pas remplis les champs KION !");
            }

            Model.User u = userService.Login(username, password);
            if (u == null) {
                MessageBox.Show("Identifiants invalides");
                return; 
            }

            this.Hide();
          
                new AdminForm(u).Show();
          
        }

        private void lblForgetPassword_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            MessageBox.Show("Veuillez Contactez un administrateur pour réinitialiser votre mot de passe.", "Réinitialisation du mot de passe", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
