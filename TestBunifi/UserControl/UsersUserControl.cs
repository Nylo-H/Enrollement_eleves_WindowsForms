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

namespace TestBunifi
{
    public partial class UsersUserControl : UserControl
    {
        private string selectedPhotoPath; // chemin temporaire
        private UserBLL userService = new UserBLL();
        private List<User> allUsers;
        private BindingSource usersBindingSource = new BindingSource();

        private DataTable usersTable;
        private DataView usersView;
        private User selectedUser;




        public UsersUserControl()
        {
            InitializeComponent();
        }

        private void UsersUserControl_Load(object sender, EventArgs e)
        {
            dgvUsers.AutoGenerateColumns = false;
            dgvUsers.Columns.Clear();


            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Username",
                HeaderText = "Username"
            });

            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Nom",
                HeaderText = "Nom"
            });

            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Prenom",
                HeaderText = "Prénom"
            });

            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Sexe",
                HeaderText = "Sexe"
            });

            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Role",
                HeaderText = "Rôle"
            });


            DataGridViewImageColumn imgCol = new DataGridViewImageColumn
            {
                Name = "Photo",
                HeaderText = "Photo",
                ImageLayout = DataGridViewImageCellLayout.Zoom,
            };
            dgvUsers.Columns.Add(imgCol);

            dgvUsers.RowTemplate.Height = 20;


            LoadUsers();
        }

        private void lblNom_Click(object sender, EventArgs e)
        {

        }

        private void txtPrenom_TextChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void btnImage_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Images (*.jpg;*.png)|*.jpg;*.png";
                ofd.Title = "Choisir une photo";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    selectedPhotoPath = ofd.FileName;
                    picturePhoto.Image = Image.FromFile(selectedPhotoPath);
                }

            }
        }

        private string SaveUserPhoto(string sourceFile)
        {
            if (string.IsNullOrWhiteSpace(sourceFile))
                return null;

            string dir = Path.Combine(Application.StartupPath, "Photos");

            if (!Directory.Exists(dir))
                Directory.CreateDirectory(dir);

            string fileName = Guid.NewGuid() + Path.GetExtension(sourceFile);
            string destPath = Path.Combine(dir, fileName);

            File.Copy(sourceFile, destPath, true);
            return destPath; // chemin final (DB)
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            // 1. Validation minimale UI
            if (string.IsNullOrWhiteSpace(txtNom.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text) || string.IsNullOrWhiteSpace(txtPrenom.Text) || string.IsNullOrWhiteSpace(txtCPassword.Text) ||
                cmbRole.SelectedIndex == -1)
            {
                MessageBox.Show("Veuillez remplir tous les champs obligatoires");
                return;
            }
            else if (txtCPassword.Text != txtPassword.Text)
            {
                MessageBox.Show("Le mot de passe de confirmation et le mot de passe sont incorrect");
                return;
            }
            else if (txtPassword.TextLength <= 8)
            {
                MessageBox.Show("Le mot de passe doit avoir plus de 08 lettres");
                return;
            }

            string finalPhotoPath = null;

            try
            {
                // 2. Sauvegarde photo sur disque
                finalPhotoPath = SaveUserPhoto(selectedPhotoPath);

                // 3. Appel BLL (logique métier)
                userService.Register(
                    txtUsername.Text.Trim(),
                    txtNom.Text.Trim(),
                    txtPrenom.Text.Trim(),
                    cmbRole.SelectedItem.ToString(),
                    txtPassword.Text,
                    finalPhotoPath,
                    cmbSexe.SelectedItem.ToString()
                );

                MessageBox.Show("Utilisateur créé avec succès");

                // 4. Reset formulaire
                ClearForm();
                LoadUsers();
            }
            catch (Exception ex)
            {
                // 5. Nettoyage si erreur
                if (!string.IsNullOrEmpty(finalPhotoPath) && File.Exists(finalPhotoPath))
                    File.Delete(finalPhotoPath);

                // 6. Messages métier
                if (ex.Message == "USERNAME_ALREADY_EXISTS")
                    MessageBox.Show("Ce nom d'utilisateur est déjà utilisé");
                else if (ex.Message == "INVALID_INPUT")
                    MessageBox.Show("Données invalides");
                else
                    MessageBox.Show("Erreur lors de la création de l'utilisateur");
            }
        }

        private void ClearForm()
        {
            txtNom.Clear();
            txtPrenom.Clear();
            txtPassword.Clear();
            txtCPassword.Clear();
            txtUsername.Clear();
            cmbRole.SelectedIndex = -1;
            cmbSexe.SelectedIndex = -1;
            picturePhoto.Image = null;
        }

        private void cmbRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void LoadUsers()
        {
            allUsers = userService.GetAllUsers();

            usersBindingSource.DataSource = allUsers;
            dgvUsers.DataSource = usersBindingSource;
            //dgvUsers.AutoGenerateColumns = false;
            //dgvUsers.DataSource = null;
            //dgvUsers.DataSource = userService.GetAllUsers();
        }

        private void dgvUsers_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvUsers.Columns[e.ColumnIndex].Name != "Photo") return;

            // Défense contre l'incohérence transitoire
            if (e.RowIndex >= usersBindingSource.Count) 
            {
                e.Value = null;
                return;
            }

            var user = usersBindingSource[e.RowIndex] as User;
            if (user == null)
            {
                e.Value = null;
                return;
            }

            if (!string.IsNullOrEmpty(user.PhotoPath) && File.Exists(user.PhotoPath))
            {
                using (var fs = new FileStream(user.PhotoPath, FileMode.Open, FileAccess.Read))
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

        private void ApplyFilters()
        {
            IEnumerable<User> query = allUsers;


            if (!string.IsNullOrWhiteSpace(txtNom.Text))
            {
                string v = txtNom.Text.ToLower();
                query = query.Where(u => u.Nom.ToLower().Contains(v));
            }

            if (!string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                string v = txtUsername.Text.ToLower();
                query = query.Where(u => u.Nom.ToLower().Contains(v));
            }

            if (!string.IsNullOrWhiteSpace(txtPrenom.Text))
            {
                string v = txtPrenom.Text.ToLower();
                query = query.Where(u => u.Prenom.ToLower().Contains(v));
            }

            if (cmbSexe.SelectedIndex != -1)
            {
                string sexe = cmbSexe.SelectedItem.ToString();
                query = query.Where(u => u.Sexe == sexe);
            }

            if (cmbRole.SelectedIndex != -1)
            {
                string role = cmbRole.SelectedItem.ToString();
                query = query.Where(u => u.Role == role);
            }

            usersBindingSource.DataSource = query.ToList();
        }

        private void txtNom_TextChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void cmbSexe_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        //Pour charger les infos de l'utilisateur cliqué 

        private void LoadUserToForm(User user)
        {   
            txtUsername.Text = user.Username;
            txtNom.Text = user.Nom;
            txtPrenom.Text = user.Prenom;
            cmbSexe.SelectedItem = user.Sexe;
            cmbRole.SelectedItem = user.Role;

            if (!string.IsNullOrEmpty(user.PhotoPath) && File.Exists(user.PhotoPath))
            {
                using (var fs = new FileStream(user.PhotoPath, FileMode.Open, FileAccess.Read))
                {
                    picturePhoto.Image = Image.FromStream(fs);
                }
            }
            else
            {
                picturePhoto.Image = null;
            }
        }

        private void dgvUsers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            selectedUser = dgvUsers.Rows[e.RowIndex].DataBoundItem as User;
            if (selectedUser == null) return;

            LoadUserToForm(selectedUser);
        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            ClearForm();
            selectedUser = null;
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            if (selectedUser == null)
            {
                MessageBox.Show("Veuillez sélectionner un utilisateur");
                return;
            }

            // Vérifier les champs obligatoires hors mot de passe
            if (string.IsNullOrWhiteSpace(txtNom.Text) ||
                string.IsNullOrWhiteSpace(txtPrenom.Text) ||
                cmbRole.SelectedIndex == -1)
            {
                MessageBox.Show("Veuillez remplir tous les champs obligatoires");
                return;
            }

            // Vérifier le mot de passe uniquement si saisi
            string passwordToSave = selectedUser.PasswordHash; // garder l’ancien par défaut
            if (!string.IsNullOrWhiteSpace(txtPassword.Text) || !string.IsNullOrWhiteSpace(txtCPassword.Text))
            {
                if (txtCPassword.Text != txtPassword.Text)
                {
                    MessageBox.Show("Le mot de passe de confirmation et le mot de passe sont incorrect");
                    return;
                }
                else if (txtPassword.TextLength <= 8)
                {
                    MessageBox.Show("Le mot de passe doit avoir plus de 08 lettres");
                    return;
                }

                passwordToSave = txtPassword.Text.Trim(); // nouveau mot de passe validé
            }

            try
            {
                string newPhotoPath = selectedUser.PhotoPath;

                if (!string.IsNullOrEmpty(selectedPhotoPath))
                {
                    newPhotoPath = SaveUserPhoto(selectedPhotoPath);
                }

                userService.UpdateUser(
                    selectedUser.Id,
                    txtUsername.Text.Trim(),
                    txtNom.Text.Trim(),
                    txtPrenom.Text.Trim(),
                    passwordToSave,
                    cmbRole.SelectedItem.ToString(),
                    cmbSexe.SelectedItem.ToString(),
                    newPhotoPath
                );

                MessageBox.Show("Utilisateur modifié avec succès");

                LoadUsers();
                ClearForm();
                selectedUser = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de la modification " + ex.Message);
            }

        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            if (selectedUser == null)
            {
                MessageBox.Show("Veuillez sélectionner un utilisateur");
                return;
            }

            var confirm = MessageBox.Show(
                $"Supprimer l'utilisateur {selectedUser.Username} ?",
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                userService.DeleteUser(selectedUser.Id);

                if (!string.IsNullOrEmpty(selectedUser.PhotoPath) && File.Exists(selectedUser.PhotoPath))
                    File.Delete(selectedUser.PhotoPath);

                MessageBox.Show("Utilisateur supprimé avec succès");

                LoadUsers();
                ClearForm();
                selectedUser = null;
            }
            catch (Exception ex)
            {
                {
                    MessageBox.Show("Erreur lors de la suppression" + ex.Message);
                }
            }
        }
    }
}
