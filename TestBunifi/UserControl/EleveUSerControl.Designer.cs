namespace TestBunifi
{
    partial class EleveUSerControl
    {
        /// <summary> 
        /// Variable nécessaire au concepteur.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Nettoyage des ressources utilisées.
        /// </summary>
        /// <param name="disposing">true si les ressources managées doivent être supprimées ; sinon, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur de composants

        /// <summary> 
        /// Méthode requise pour la prise en charge du concepteur - ne modifiez pas 
        /// le contenu de cette méthode avec l'éditeur de code.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EleveUSerControl));
            this.elipseUserControl = new Guna.UI2.WinForms.Guna2Elipse(this.components);
            this.txtNom = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtPrenom = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtNomTuteur = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtTelephoneTuteur = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtAdresse = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtLieuNaissance = new Guna.UI2.WinForms.Guna2TextBox();
            this.guna2ShadowPanel1 = new Guna.UI2.WinForms.Guna2ShadowPanel();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.dtpDateNaissance = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.cmbSexe = new Guna.UI2.WinForms.Guna2ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.btnAddPhoto = new Guna.UI2.WinForms.Guna2Button();
            this.btnAnnuler = new Guna.UI2.WinForms.Guna2Button();
            this.btnSupprimer = new Guna.UI2.WinForms.Guna2Button();
            this.btnModifier = new Guna.UI2.WinForms.Guna2Button();
            this.btnAjouter = new Guna.UI2.WinForms.Guna2Button();
            this.label9 = new System.Windows.Forms.Label();
            this.txtMatricule = new Guna.UI2.WinForms.Guna2TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.dgvEleves = new Bunifu.UI.WinForms.BunifuDataGridView();
            this.picturePhotoEleve = new Bunifu.UI.WinForms.BunifuPictureBox();
            this.guna2ShadowPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEleves)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picturePhotoEleve)).BeginInit();
            this.SuspendLayout();
            // 
            // elipseUserControl
            // 
            this.elipseUserControl.BorderRadius = 20;
            this.elipseUserControl.TargetControl = this;
            // 
            // txtNom
            // 
            this.txtNom.BorderRadius = 10;
            this.txtNom.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtNom.DefaultText = "";
            this.txtNom.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtNom.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtNom.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtNom.DisabledState.Parent = this.txtNom;
            this.txtNom.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtNom.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtNom.FocusedState.Parent = this.txtNom;
            this.txtNom.Font = new System.Drawing.Font("Constantia", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNom.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtNom.HoverState.Parent = this.txtNom;
            this.txtNom.Location = new System.Drawing.Point(143, 84);
            this.txtNom.Name = "txtNom";
            this.txtNom.PasswordChar = '\0';
            this.txtNom.PlaceholderText = "Entrez le nom de l\'élève";
            this.txtNom.SelectedText = "";
            this.txtNom.ShadowDecoration.Parent = this.txtNom;
            this.txtNom.Size = new System.Drawing.Size(157, 36);
            this.txtNom.TabIndex = 0;
            this.txtNom.TextChanged += new System.EventHandler(this.txtNom_TextChanged);
            // 
            // txtPrenom
            // 
            this.txtPrenom.BorderRadius = 10;
            this.txtPrenom.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtPrenom.DefaultText = "";
            this.txtPrenom.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtPrenom.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtPrenom.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtPrenom.DisabledState.Parent = this.txtPrenom;
            this.txtPrenom.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtPrenom.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtPrenom.FocusedState.Parent = this.txtPrenom;
            this.txtPrenom.Font = new System.Drawing.Font("Constantia", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPrenom.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtPrenom.HoverState.Parent = this.txtPrenom;
            this.txtPrenom.Location = new System.Drawing.Point(457, 84);
            this.txtPrenom.Name = "txtPrenom";
            this.txtPrenom.PasswordChar = '\0';
            this.txtPrenom.PlaceholderText = "Entrez le prenom de l\'élève";
            this.txtPrenom.SelectedText = "";
            this.txtPrenom.ShadowDecoration.Parent = this.txtPrenom;
            this.txtPrenom.Size = new System.Drawing.Size(157, 36);
            this.txtPrenom.TabIndex = 0;
            this.txtPrenom.TextChanged += new System.EventHandler(this.txtPrenom_TextChanged);
            // 
            // txtNomTuteur
            // 
            this.txtNomTuteur.BorderRadius = 10;
            this.txtNomTuteur.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtNomTuteur.DefaultText = "";
            this.txtNomTuteur.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtNomTuteur.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtNomTuteur.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtNomTuteur.DisabledState.Parent = this.txtNomTuteur;
            this.txtNomTuteur.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtNomTuteur.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtNomTuteur.FocusedState.Parent = this.txtNomTuteur;
            this.txtNomTuteur.Font = new System.Drawing.Font("Constantia", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNomTuteur.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtNomTuteur.HoverState.Parent = this.txtNomTuteur;
            this.txtNomTuteur.Location = new System.Drawing.Point(146, 145);
            this.txtNomTuteur.Name = "txtNomTuteur";
            this.txtNomTuteur.PasswordChar = '\0';
            this.txtNomTuteur.PlaceholderText = "Entrez le nom du parent";
            this.txtNomTuteur.SelectedText = "";
            this.txtNomTuteur.ShadowDecoration.Parent = this.txtNomTuteur;
            this.txtNomTuteur.Size = new System.Drawing.Size(157, 36);
            this.txtNomTuteur.TabIndex = 0;
            this.txtNomTuteur.TextChanged += new System.EventHandler(this.txtNomTuteur_TextChanged);
            // 
            // txtTelephoneTuteur
            // 
            this.txtTelephoneTuteur.BorderRadius = 10;
            this.txtTelephoneTuteur.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtTelephoneTuteur.DefaultText = "";
            this.txtTelephoneTuteur.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtTelephoneTuteur.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtTelephoneTuteur.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtTelephoneTuteur.DisabledState.Parent = this.txtTelephoneTuteur;
            this.txtTelephoneTuteur.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtTelephoneTuteur.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtTelephoneTuteur.FocusedState.Parent = this.txtTelephoneTuteur;
            this.txtTelephoneTuteur.Font = new System.Drawing.Font("Constantia", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTelephoneTuteur.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtTelephoneTuteur.HoverState.Parent = this.txtTelephoneTuteur;
            this.txtTelephoneTuteur.Location = new System.Drawing.Point(457, 145);
            this.txtTelephoneTuteur.Name = "txtTelephoneTuteur";
            this.txtTelephoneTuteur.PasswordChar = '\0';
            this.txtTelephoneTuteur.PlaceholderText = "Entrez le telephone du tuteur";
            this.txtTelephoneTuteur.SelectedText = "";
            this.txtTelephoneTuteur.ShadowDecoration.Parent = this.txtTelephoneTuteur;
            this.txtTelephoneTuteur.Size = new System.Drawing.Size(157, 36);
            this.txtTelephoneTuteur.TabIndex = 0;
            this.txtTelephoneTuteur.TextChanged += new System.EventHandler(this.txtTelephoneTuteur_TextChanged);
            // 
            // txtAdresse
            // 
            this.txtAdresse.BorderRadius = 10;
            this.txtAdresse.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtAdresse.DefaultText = "";
            this.txtAdresse.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtAdresse.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtAdresse.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtAdresse.DisabledState.Parent = this.txtAdresse;
            this.txtAdresse.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtAdresse.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtAdresse.FocusedState.Parent = this.txtAdresse;
            this.txtAdresse.Font = new System.Drawing.Font("Constantia", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAdresse.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtAdresse.HoverState.Parent = this.txtAdresse;
            this.txtAdresse.Location = new System.Drawing.Point(143, 216);
            this.txtAdresse.Name = "txtAdresse";
            this.txtAdresse.PasswordChar = '\0';
            this.txtAdresse.PlaceholderText = "Entrez l\'adresse de l\'élève";
            this.txtAdresse.SelectedText = "";
            this.txtAdresse.ShadowDecoration.Parent = this.txtAdresse;
            this.txtAdresse.Size = new System.Drawing.Size(157, 36);
            this.txtAdresse.TabIndex = 0;
            this.txtAdresse.TextChanged += new System.EventHandler(this.txtAdresse_TextChanged);
            // 
            // txtLieuNaissance
            // 
            this.txtLieuNaissance.BorderRadius = 10;
            this.txtLieuNaissance.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtLieuNaissance.DefaultText = "";
            this.txtLieuNaissance.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtLieuNaissance.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtLieuNaissance.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtLieuNaissance.DisabledState.Parent = this.txtLieuNaissance;
            this.txtLieuNaissance.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtLieuNaissance.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtLieuNaissance.FocusedState.Parent = this.txtLieuNaissance;
            this.txtLieuNaissance.Font = new System.Drawing.Font("Constantia", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLieuNaissance.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtLieuNaissance.HoverState.Parent = this.txtLieuNaissance;
            this.txtLieuNaissance.Location = new System.Drawing.Point(457, 283);
            this.txtLieuNaissance.Name = "txtLieuNaissance";
            this.txtLieuNaissance.PasswordChar = '\0';
            this.txtLieuNaissance.PlaceholderText = "Entre le lieu de naissance";
            this.txtLieuNaissance.SelectedText = "";
            this.txtLieuNaissance.ShadowDecoration.Parent = this.txtLieuNaissance;
            this.txtLieuNaissance.Size = new System.Drawing.Size(157, 36);
            this.txtLieuNaissance.TabIndex = 0;
            this.txtLieuNaissance.TextChanged += new System.EventHandler(this.txtLieuNaissance_TextChanged);
            // 
            // guna2ShadowPanel1
            // 
            this.guna2ShadowPanel1.BackColor = System.Drawing.Color.Transparent;
            this.guna2ShadowPanel1.Controls.Add(this.label9);
            this.guna2ShadowPanel1.Controls.Add(this.btnAddPhoto);
            this.guna2ShadowPanel1.Controls.Add(this.picturePhotoEleve);
            this.guna2ShadowPanel1.Controls.Add(this.cmbSexe);
            this.guna2ShadowPanel1.Controls.Add(this.dtpDateNaissance);
            this.guna2ShadowPanel1.Controls.Add(this.label8);
            this.guna2ShadowPanel1.Controls.Add(this.label7);
            this.guna2ShadowPanel1.Controls.Add(this.label4);
            this.guna2ShadowPanel1.Controls.Add(this.label3);
            this.guna2ShadowPanel1.Controls.Add(this.label6);
            this.guna2ShadowPanel1.Controls.Add(this.label5);
            this.guna2ShadowPanel1.Controls.Add(this.label10);
            this.guna2ShadowPanel1.Controls.Add(this.label2);
            this.guna2ShadowPanel1.Controls.Add(this.label1);
            this.guna2ShadowPanel1.Controls.Add(this.txtPrenom);
            this.guna2ShadowPanel1.Controls.Add(this.txtNom);
            this.guna2ShadowPanel1.Controls.Add(this.txtTelephoneTuteur);
            this.guna2ShadowPanel1.Controls.Add(this.txtMatricule);
            this.guna2ShadowPanel1.Controls.Add(this.txtNomTuteur);
            this.guna2ShadowPanel1.Controls.Add(this.txtLieuNaissance);
            this.guna2ShadowPanel1.Controls.Add(this.txtAdresse);
            this.guna2ShadowPanel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.guna2ShadowPanel1.FillColor = System.Drawing.Color.White;
            this.guna2ShadowPanel1.Location = new System.Drawing.Point(0, 0);
            this.guna2ShadowPanel1.Name = "guna2ShadowPanel1";
            this.guna2ShadowPanel1.ShadowColor = System.Drawing.Color.Black;
            this.guna2ShadowPanel1.ShadowShift = 3;
            this.guna2ShadowPanel1.Size = new System.Drawing.Size(919, 386);
            this.guna2ShadowPanel1.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Constantia", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(43, 95);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(35, 15);
            this.label1.TabIndex = 1;
            this.label1.Text = "Nom";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Constantia", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(43, 159);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(92, 15);
            this.label2.TabIndex = 1;
            this.label2.Text = "Nom du Tuteur";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Constantia", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(334, 95);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(52, 15);
            this.label3.TabIndex = 1;
            this.label3.Text = "Prenom";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Constantia", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(334, 159);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(106, 15);
            this.label4.TabIndex = 1;
            this.label4.Text = "Telephone Tuteur";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Constantia", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(43, 230);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(50, 15);
            this.label5.TabIndex = 1;
            this.label5.Text = "Adresse";
            // 
            // dtpDateNaissance
            // 
            this.dtpDateNaissance.BorderRadius = 10;
            this.dtpDateNaissance.CheckedState.Parent = this.dtpDateNaissance;
            this.dtpDateNaissance.FillColor = System.Drawing.Color.Gainsboro;
            this.dtpDateNaissance.Format = System.Windows.Forms.DateTimePickerFormat.Long;
            this.dtpDateNaissance.HoverState.Parent = this.dtpDateNaissance;
            this.dtpDateNaissance.Location = new System.Drawing.Point(143, 283);
            this.dtpDateNaissance.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtpDateNaissance.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtpDateNaissance.Name = "dtpDateNaissance";
            this.dtpDateNaissance.ShadowDecoration.Depth = 50;
            this.dtpDateNaissance.ShadowDecoration.Parent = this.dtpDateNaissance;
            this.dtpDateNaissance.ShadowDecoration.Shadow = new System.Windows.Forms.Padding(100);
            this.dtpDateNaissance.Size = new System.Drawing.Size(174, 36);
            this.dtpDateNaissance.TabIndex = 2;
            this.dtpDateNaissance.Value = new System.DateTime(2026, 2, 1, 15, 16, 0, 660);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Constantia", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(33, 297);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(107, 15);
            this.label6.TabIndex = 1;
            this.label6.Text = "Date de naissance";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Constantia", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(350, 297);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(31, 15);
            this.label7.TabIndex = 1;
            this.label7.Text = "Lieu";
            // 
            // cmbSexe
            // 
            this.cmbSexe.BackColor = System.Drawing.Color.Transparent;
            this.cmbSexe.BorderRadius = 10;
            this.cmbSexe.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbSexe.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSexe.FocusedColor = System.Drawing.Color.Empty;
            this.cmbSexe.FocusedState.Parent = this.cmbSexe;
            this.cmbSexe.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbSexe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbSexe.FormattingEnabled = true;
            this.cmbSexe.HoverState.Parent = this.cmbSexe;
            this.cmbSexe.ItemHeight = 30;
            this.cmbSexe.Items.AddRange(new object[] {
            "Homme",
            "Femme"});
            this.cmbSexe.ItemsAppearance.Parent = this.cmbSexe;
            this.cmbSexe.Location = new System.Drawing.Point(457, 216);
            this.cmbSexe.Name = "cmbSexe";
            this.cmbSexe.ShadowDecoration.Parent = this.cmbSexe;
            this.cmbSexe.Size = new System.Drawing.Size(157, 36);
            this.cmbSexe.TabIndex = 3;
            this.cmbSexe.SelectedIndexChanged += new System.EventHandler(this.cmbSexe_SelectedIndexChanged);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Constantia", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(350, 230);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(32, 15);
            this.label8.TabIndex = 1;
            this.label8.Text = "Sexe";
            // 
            // btnAddPhoto
            // 
            this.btnAddPhoto.BorderRadius = 10;
            this.btnAddPhoto.CheckedState.Parent = this.btnAddPhoto;
            this.btnAddPhoto.CustomImages.Parent = this.btnAddPhoto;
            this.btnAddPhoto.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnAddPhoto.ForeColor = System.Drawing.Color.White;
            this.btnAddPhoto.HoverState.Parent = this.btnAddPhoto;
            this.btnAddPhoto.Location = new System.Drawing.Point(725, 279);
            this.btnAddPhoto.Name = "btnAddPhoto";
            this.btnAddPhoto.ShadowDecoration.Parent = this.btnAddPhoto;
            this.btnAddPhoto.Size = new System.Drawing.Size(135, 31);
            this.btnAddPhoto.TabIndex = 5;
            this.btnAddPhoto.Text = "Parcourir";
            this.btnAddPhoto.Click += new System.EventHandler(this.btnAddPhoto_Click);
            // 
            // btnAnnuler
            // 
            this.btnAnnuler.BorderRadius = 10;
            this.btnAnnuler.CheckedState.Parent = this.btnAnnuler;
            this.btnAnnuler.CustomImages.Parent = this.btnAnnuler;
            this.btnAnnuler.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btnAnnuler.Font = new System.Drawing.Font("Constantia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAnnuler.ForeColor = System.Drawing.Color.DimGray;
            this.btnAnnuler.HoverState.Parent = this.btnAnnuler;
            this.btnAnnuler.Location = new System.Drawing.Point(741, 403);
            this.btnAnnuler.Name = "btnAnnuler";
            this.btnAnnuler.ShadowDecoration.Parent = this.btnAnnuler;
            this.btnAnnuler.Size = new System.Drawing.Size(153, 45);
            this.btnAnnuler.TabIndex = 8;
            this.btnAnnuler.Text = "Annuler";
            this.btnAnnuler.Click += new System.EventHandler(this.btnAnnuler_Click);
            // 
            // btnSupprimer
            // 
            this.btnSupprimer.BorderRadius = 10;
            this.btnSupprimer.CheckedState.Parent = this.btnSupprimer;
            this.btnSupprimer.CustomImages.Parent = this.btnSupprimer;
            this.btnSupprimer.FillColor = System.Drawing.Color.Red;
            this.btnSupprimer.Font = new System.Drawing.Font("Constantia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSupprimer.ForeColor = System.Drawing.Color.White;
            this.btnSupprimer.HoverState.Parent = this.btnSupprimer;
            this.btnSupprimer.Location = new System.Drawing.Point(508, 403);
            this.btnSupprimer.Name = "btnSupprimer";
            this.btnSupprimer.ShadowDecoration.Parent = this.btnSupprimer;
            this.btnSupprimer.Size = new System.Drawing.Size(153, 45);
            this.btnSupprimer.TabIndex = 9;
            this.btnSupprimer.Text = "Supprimer";
            this.btnSupprimer.Click += new System.EventHandler(this.btnSupprimer_Click);
            // 
            // btnModifier
            // 
            this.btnModifier.BorderRadius = 10;
            this.btnModifier.CheckedState.Parent = this.btnModifier;
            this.btnModifier.CustomImages.Parent = this.btnModifier;
            this.btnModifier.FillColor = System.Drawing.Color.Blue;
            this.btnModifier.Font = new System.Drawing.Font("Constantia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnModifier.ForeColor = System.Drawing.Color.White;
            this.btnModifier.HoverState.Parent = this.btnModifier;
            this.btnModifier.Location = new System.Drawing.Point(272, 403);
            this.btnModifier.Name = "btnModifier";
            this.btnModifier.ShadowDecoration.Parent = this.btnModifier;
            this.btnModifier.Size = new System.Drawing.Size(153, 45);
            this.btnModifier.TabIndex = 10;
            this.btnModifier.Text = "Modifier";
            this.btnModifier.Click += new System.EventHandler(this.btnModifier_Click);
            // 
            // btnAjouter
            // 
            this.btnAjouter.BorderRadius = 10;
            this.btnAjouter.CheckedState.Parent = this.btnAjouter;
            this.btnAjouter.CustomImages.Parent = this.btnAjouter;
            this.btnAjouter.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btnAjouter.Font = new System.Drawing.Font("Constantia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAjouter.ForeColor = System.Drawing.Color.White;
            this.btnAjouter.HoverState.Parent = this.btnAjouter;
            this.btnAjouter.Location = new System.Drawing.Point(43, 403);
            this.btnAjouter.Name = "btnAjouter";
            this.btnAjouter.ShadowDecoration.Parent = this.btnAjouter;
            this.btnAjouter.Size = new System.Drawing.Size(153, 45);
            this.btnAjouter.TabIndex = 11;
            this.btnAjouter.Text = "Ajouter";
            this.btnAjouter.Click += new System.EventHandler(this.btnAjouter_Click);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Book Antiqua", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(300, 18);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(255, 26);
            this.label9.TabIndex = 6;
            this.label9.Text = "Gestion des Enrôlements";
            // 
            // txtMatricule
            // 
            this.txtMatricule.BorderRadius = 10;
            this.txtMatricule.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtMatricule.DefaultText = "";
            this.txtMatricule.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtMatricule.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtMatricule.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtMatricule.DisabledState.Parent = this.txtMatricule;
            this.txtMatricule.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtMatricule.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtMatricule.FocusedState.Parent = this.txtMatricule;
            this.txtMatricule.Font = new System.Drawing.Font("Constantia", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMatricule.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtMatricule.HoverState.Parent = this.txtMatricule;
            this.txtMatricule.Location = new System.Drawing.Point(143, 339);
            this.txtMatricule.Name = "txtMatricule";
            this.txtMatricule.PasswordChar = '\0';
            this.txtMatricule.PlaceholderText = "?matricule";
            this.txtMatricule.SelectedText = "";
            this.txtMatricule.ShadowDecoration.Parent = this.txtMatricule;
            this.txtMatricule.Size = new System.Drawing.Size(157, 36);
            this.txtMatricule.TabIndex = 0;
            this.txtMatricule.TextChanged += new System.EventHandler(this.txtMatricule_TextChanged);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Constantia", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(40, 350);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(62, 15);
            this.label10.TabIndex = 1;
            this.label10.Text = "Matricule";
            // 
            // dgvEleves
            // 
            this.dgvEleves.AllowCustomTheming = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(251)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            this.dgvEleves.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvEleves.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvEleves.BackgroundColor = System.Drawing.Color.White;
            this.dgvEleves.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvEleves.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvEleves.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.DodgerBlue;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI Semibold", 11.75F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(115)))), ((int)(((byte)(204)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvEleves.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvEleves.ColumnHeadersHeight = 40;
            this.dgvEleves.CurrentTheme.AlternatingRowsStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(251)))), ((int)(((byte)(255)))));
            this.dgvEleves.CurrentTheme.AlternatingRowsStyle.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold);
            this.dgvEleves.CurrentTheme.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Black;
            this.dgvEleves.CurrentTheme.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(232)))), ((int)(((byte)(255)))));
            this.dgvEleves.CurrentTheme.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Black;
            this.dgvEleves.CurrentTheme.BackColor = System.Drawing.Color.White;
            this.dgvEleves.CurrentTheme.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(221)))), ((int)(((byte)(238)))), ((int)(((byte)(255)))));
            this.dgvEleves.CurrentTheme.HeaderStyle.BackColor = System.Drawing.Color.DodgerBlue;
            this.dgvEleves.CurrentTheme.HeaderStyle.Font = new System.Drawing.Font("Segoe UI Semibold", 11.75F, System.Drawing.FontStyle.Bold);
            this.dgvEleves.CurrentTheme.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dgvEleves.CurrentTheme.HeaderStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(115)))), ((int)(((byte)(204)))));
            this.dgvEleves.CurrentTheme.HeaderStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvEleves.CurrentTheme.Name = null;
            this.dgvEleves.CurrentTheme.RowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvEleves.CurrentTheme.RowsStyle.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold);
            this.dgvEleves.CurrentTheme.RowsStyle.ForeColor = System.Drawing.Color.Black;
            this.dgvEleves.CurrentTheme.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(232)))), ((int)(((byte)(255)))));
            this.dgvEleves.CurrentTheme.RowsStyle.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(232)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvEleves.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvEleves.EnableHeadersVisualStyles = false;
            this.dgvEleves.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(221)))), ((int)(((byte)(238)))), ((int)(((byte)(255)))));
            this.dgvEleves.HeaderBackColor = System.Drawing.Color.DodgerBlue;
            this.dgvEleves.HeaderBgColor = System.Drawing.Color.Empty;
            this.dgvEleves.HeaderForeColor = System.Drawing.Color.White;
            this.dgvEleves.Location = new System.Drawing.Point(11, 473);
            this.dgvEleves.Name = "dgvEleves";
            this.dgvEleves.RowHeadersVisible = false;
            this.dgvEleves.RowTemplate.Height = 40;
            this.dgvEleves.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvEleves.Size = new System.Drawing.Size(898, 206);
            this.dgvEleves.TabIndex = 12;
            this.dgvEleves.Theme = Bunifu.UI.WinForms.BunifuDataGridView.PresetThemes.Light;
            this.dgvEleves.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvEleves_CellClick_1);
            this.dgvEleves.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvEleves_CellDoubleClick);
            this.dgvEleves.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvEleves_CellFormatting_1);
            // 
            // picturePhotoEleve
            // 
            this.picturePhotoEleve.AllowFocused = false;
            this.picturePhotoEleve.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.picturePhotoEleve.AutoSizeHeight = true;
            this.picturePhotoEleve.BorderRadius = 77;
            this.picturePhotoEleve.Image = ((System.Drawing.Image)(resources.GetObject("picturePhotoEleve.Image")));
            this.picturePhotoEleve.IsCircle = true;
            this.picturePhotoEleve.Location = new System.Drawing.Point(716, 91);
            this.picturePhotoEleve.Name = "picturePhotoEleve";
            this.picturePhotoEleve.Size = new System.Drawing.Size(155, 155);
            this.picturePhotoEleve.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picturePhotoEleve.TabIndex = 4;
            this.picturePhotoEleve.TabStop = false;
            this.picturePhotoEleve.Type = Bunifu.UI.WinForms.BunifuPictureBox.Types.Circle;
            // 
            // EleveUSerControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.dgvEleves);
            this.Controls.Add(this.btnAnnuler);
            this.Controls.Add(this.btnSupprimer);
            this.Controls.Add(this.btnModifier);
            this.Controls.Add(this.btnAjouter);
            this.Controls.Add(this.guna2ShadowPanel1);
            this.Name = "EleveUSerControl";
            this.Size = new System.Drawing.Size(919, 707);
            this.Load += new System.EventHandler(this.EleveUSerControl_Load);
            this.guna2ShadowPanel1.ResumeLayout(false);
            this.guna2ShadowPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEleves)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picturePhotoEleve)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Elipse elipseUserControl;
        private Guna.UI2.WinForms.Guna2TextBox txtPrenom;
        private Guna.UI2.WinForms.Guna2TextBox txtTelephoneTuteur;
        private Guna.UI2.WinForms.Guna2TextBox txtAdresse;
        private Guna.UI2.WinForms.Guna2TextBox txtNomTuteur;
        private Guna.UI2.WinForms.Guna2TextBox txtNom;
        private Guna.UI2.WinForms.Guna2TextBox txtLieuNaissance;
        private Guna.UI2.WinForms.Guna2ShadowPanel guna2ShadowPanel1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label5;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpDateNaissance;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private Guna.UI2.WinForms.Guna2ComboBox cmbSexe;
        private System.Windows.Forms.Label label8;
        private Guna.UI2.WinForms.Guna2Button btnAddPhoto;
        private Bunifu.UI.WinForms.BunifuPictureBox picturePhotoEleve;
        private Guna.UI2.WinForms.Guna2Button btnAnnuler;
        private Guna.UI2.WinForms.Guna2Button btnSupprimer;
        private Guna.UI2.WinForms.Guna2Button btnModifier;
        private Guna.UI2.WinForms.Guna2Button btnAjouter;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private Guna.UI2.WinForms.Guna2TextBox txtMatricule;
        private Bunifu.UI.WinForms.BunifuDataGridView dgvEleves;
    }
}
