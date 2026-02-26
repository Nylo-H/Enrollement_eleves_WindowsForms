namespace TestBunifi.UI
{
    partial class InscriptionEleve
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(InscriptionEleve));
            Bunifu.UI.WinForms.BunifuTextBox.StateProperties stateProperties9 = new Bunifu.UI.WinForms.BunifuTextBox.StateProperties();
            Bunifu.UI.WinForms.BunifuTextBox.StateProperties stateProperties10 = new Bunifu.UI.WinForms.BunifuTextBox.StateProperties();
            Bunifu.UI.WinForms.BunifuTextBox.StateProperties stateProperties11 = new Bunifu.UI.WinForms.BunifuTextBox.StateProperties();
            Bunifu.UI.WinForms.BunifuTextBox.StateProperties stateProperties12 = new Bunifu.UI.WinForms.BunifuTextBox.StateProperties();
            this.guna2Elipse1 = new Guna.UI2.WinForms.Guna2Elipse(this.components);
            this.btnAnnuler = new Guna.UI2.WinForms.Guna2Button();
            this.btnInscription = new Guna.UI2.WinForms.Guna2Button();
            this.btnModifier = new Guna.UI2.WinForms.Guna2Button();
            this.lblMatricule = new System.Windows.Forms.Label();
            this.lblNom = new System.Windows.Forms.Label();
            this.lblPrenom = new System.Windows.Forms.Label();
            this.pictureEleve = new Bunifu.UI.WinForms.BunifuPictureBox();
            this.btnClose = new Guna.UI2.WinForms.Guna2Button();
            this.cmbClasse = new Guna.UI2.WinForms.Guna2ComboBox();
            this.txtTri = new Bunifu.UI.WinForms.BunifuTextBox();
            this.guna2ShadowPanel1 = new Guna.UI2.WinForms.Guna2ShadowPanel();
            this.lblStatut = new System.Windows.Forms.Label();
            this.lblClasse = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureEleve)).BeginInit();
            this.guna2ShadowPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // guna2Elipse1
            // 
            this.guna2Elipse1.BorderRadius = 20;
            this.guna2Elipse1.TargetControl = this;
            // 
            // btnAnnuler
            // 
            this.btnAnnuler.BorderRadius = 10;
            this.btnAnnuler.CheckedState.Parent = this.btnAnnuler;
            this.btnAnnuler.CustomImages.Parent = this.btnAnnuler;
            this.btnAnnuler.FillColor = System.Drawing.Color.Yellow;
            this.btnAnnuler.Font = new System.Drawing.Font("Constantia", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAnnuler.ForeColor = System.Drawing.Color.Black;
            this.btnAnnuler.HoverState.Parent = this.btnAnnuler;
            this.btnAnnuler.Location = new System.Drawing.Point(579, 241);
            this.btnAnnuler.Name = "btnAnnuler";
            this.btnAnnuler.ShadowDecoration.Parent = this.btnAnnuler;
            this.btnAnnuler.Size = new System.Drawing.Size(180, 45);
            this.btnAnnuler.TabIndex = 11;
            this.btnAnnuler.Text = "Annuler";
            this.btnAnnuler.Click += new System.EventHandler(this.btnAnnuler_Click);
            // 
            // btnInscription
            // 
            this.btnInscription.BorderRadius = 10;
            this.btnInscription.CheckedState.Parent = this.btnInscription;
            this.btnInscription.CustomImages.Parent = this.btnInscription;
            this.btnInscription.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btnInscription.Font = new System.Drawing.Font("Constantia", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnInscription.ForeColor = System.Drawing.Color.White;
            this.btnInscription.HoverState.Parent = this.btnInscription;
            this.btnInscription.Location = new System.Drawing.Point(579, 114);
            this.btnInscription.Name = "btnInscription";
            this.btnInscription.ShadowDecoration.Parent = this.btnInscription;
            this.btnInscription.Size = new System.Drawing.Size(180, 45);
            this.btnInscription.TabIndex = 12;
            this.btnInscription.Text = "Inscrire";
            this.btnInscription.Click += new System.EventHandler(this.btnInscription_Click);
            // 
            // btnModifier
            // 
            this.btnModifier.BorderRadius = 10;
            this.btnModifier.CheckedState.Parent = this.btnModifier;
            this.btnModifier.CustomImages.Parent = this.btnModifier;
            this.btnModifier.FillColor = System.Drawing.Color.DeepSkyBlue;
            this.btnModifier.Font = new System.Drawing.Font("Constantia", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnModifier.ForeColor = System.Drawing.Color.White;
            this.btnModifier.HoverState.Parent = this.btnModifier;
            this.btnModifier.Location = new System.Drawing.Point(579, 177);
            this.btnModifier.Name = "btnModifier";
            this.btnModifier.ShadowDecoration.Parent = this.btnModifier;
            this.btnModifier.Size = new System.Drawing.Size(180, 45);
            this.btnModifier.TabIndex = 12;
            this.btnModifier.Text = "Modifier";
            this.btnModifier.Click += new System.EventHandler(this.btnModifier_Click);
            // 
            // lblMatricule
            // 
            this.lblMatricule.AutoSize = true;
            this.lblMatricule.BackColor = System.Drawing.Color.White;
            this.lblMatricule.Font = new System.Drawing.Font("Constantia", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMatricule.Location = new System.Drawing.Point(351, 126);
            this.lblMatricule.Name = "lblMatricule";
            this.lblMatricule.Size = new System.Drawing.Size(77, 19);
            this.lblMatricule.TabIndex = 13;
            this.lblMatricule.Text = "Matricule";
            // 
            // lblNom
            // 
            this.lblNom.AutoSize = true;
            this.lblNom.BackColor = System.Drawing.Color.White;
            this.lblNom.Font = new System.Drawing.Font("Constantia", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNom.Location = new System.Drawing.Point(351, 165);
            this.lblNom.Name = "lblNom";
            this.lblNom.Size = new System.Drawing.Size(44, 19);
            this.lblNom.TabIndex = 13;
            this.lblNom.Text = "Nom";
            // 
            // lblPrenom
            // 
            this.lblPrenom.AutoSize = true;
            this.lblPrenom.BackColor = System.Drawing.Color.White;
            this.lblPrenom.Font = new System.Drawing.Font("Constantia", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPrenom.Location = new System.Drawing.Point(351, 208);
            this.lblPrenom.Name = "lblPrenom";
            this.lblPrenom.Size = new System.Drawing.Size(64, 19);
            this.lblPrenom.TabIndex = 13;
            this.lblPrenom.Text = "Prenom";
            // 
            // pictureEleve
            // 
            this.pictureEleve.AllowFocused = false;
            this.pictureEleve.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.pictureEleve.AutoSizeHeight = true;
            this.pictureEleve.BorderRadius = 50;
            this.pictureEleve.Image = ((System.Drawing.Image)(resources.GetObject("pictureEleve.Image")));
            this.pictureEleve.IsCircle = true;
            this.pictureEleve.Location = new System.Drawing.Point(12, 124);
            this.pictureEleve.Name = "pictureEleve";
            this.pictureEleve.Size = new System.Drawing.Size(155, 155);
            this.pictureEleve.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureEleve.TabIndex = 0;
            this.pictureEleve.TabStop = false;
            this.pictureEleve.Type = Bunifu.UI.WinForms.BunifuPictureBox.Types.Circle;
            // 
            // btnClose
            // 
            this.btnClose.BorderRadius = 10;
            this.btnClose.CheckedState.Parent = this.btnClose;
            this.btnClose.CustomImages.Parent = this.btnClose;
            this.btnClose.FillColor = System.Drawing.Color.Red;
            this.btnClose.Font = new System.Drawing.Font("Constantia", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.HoverState.Parent = this.btnClose;
            this.btnClose.Location = new System.Drawing.Point(579, 312);
            this.btnClose.Name = "btnClose";
            this.btnClose.ShadowDecoration.Parent = this.btnClose;
            this.btnClose.Size = new System.Drawing.Size(180, 45);
            this.btnClose.TabIndex = 12;
            this.btnClose.Text = "Fermer";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // cmbClasse
            // 
            this.cmbClasse.BackColor = System.Drawing.Color.WhiteSmoke;
            this.cmbClasse.BorderRadius = 15;
            this.cmbClasse.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbClasse.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbClasse.FocusedColor = System.Drawing.Color.Empty;
            this.cmbClasse.FocusedState.Parent = this.cmbClasse;
            this.cmbClasse.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbClasse.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbClasse.FormattingEnabled = true;
            this.cmbClasse.HoverState.Parent = this.cmbClasse;
            this.cmbClasse.ItemHeight = 30;
            this.cmbClasse.ItemsAppearance.Parent = this.cmbClasse;
            this.cmbClasse.Location = new System.Drawing.Point(285, 391);
            this.cmbClasse.Name = "cmbClasse";
            this.cmbClasse.ShadowDecoration.Parent = this.cmbClasse;
            this.cmbClasse.Size = new System.Drawing.Size(258, 36);
            this.cmbClasse.TabIndex = 14;
            this.cmbClasse.SelectedIndexChanged += new System.EventHandler(this.cmbClasse_SelectedIndexChanged);
            // 
            // txtTri
            // 
            this.txtTri.AcceptsReturn = false;
            this.txtTri.AcceptsTab = false;
            this.txtTri.AnimationSpeed = 200;
            this.txtTri.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.None;
            this.txtTri.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.None;
            this.txtTri.AutoSizeHeight = true;
            this.txtTri.BackColor = System.Drawing.Color.Transparent;
            this.txtTri.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("txtTri.BackgroundImage")));
            this.txtTri.BorderColorActive = System.Drawing.Color.DodgerBlue;
            this.txtTri.BorderColorDisabled = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(204)))), ((int)(((byte)(204)))));
            this.txtTri.BorderColorHover = System.Drawing.Color.FromArgb(((int)(((byte)(105)))), ((int)(((byte)(181)))), ((int)(((byte)(255)))));
            this.txtTri.BorderColorIdle = System.Drawing.Color.Silver;
            this.txtTri.BorderRadius = 15;
            this.txtTri.BorderThickness = 1;
            this.txtTri.CharacterCase = Bunifu.UI.WinForms.BunifuTextBox.CharacterCases.Normal;
            this.txtTri.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.txtTri.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtTri.DefaultFont = new System.Drawing.Font("Segoe UI", 9.25F);
            this.txtTri.DefaultText = "";
            this.txtTri.FillColor = System.Drawing.Color.White;
            this.txtTri.HideSelection = true;
            this.txtTri.IconLeft = ((System.Drawing.Image)(resources.GetObject("txtTri.IconLeft")));
            this.txtTri.IconLeftCursor = System.Windows.Forms.Cursors.IBeam;
            this.txtTri.IconPadding = 8;
            this.txtTri.IconRight = null;
            this.txtTri.IconRightCursor = System.Windows.Forms.Cursors.IBeam;
            this.txtTri.Lines = new string[0];
            this.txtTri.Location = new System.Drawing.Point(38, 388);
            this.txtTri.MaxLength = 32767;
            this.txtTri.MinimumSize = new System.Drawing.Size(1, 1);
            this.txtTri.Modified = false;
            this.txtTri.Multiline = false;
            this.txtTri.Name = "txtTri";
            stateProperties9.BorderColor = System.Drawing.Color.DodgerBlue;
            stateProperties9.FillColor = System.Drawing.Color.Empty;
            stateProperties9.ForeColor = System.Drawing.Color.Empty;
            stateProperties9.PlaceholderForeColor = System.Drawing.Color.Empty;
            this.txtTri.OnActiveState = stateProperties9;
            stateProperties10.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(204)))), ((int)(((byte)(204)))));
            stateProperties10.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            stateProperties10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            stateProperties10.PlaceholderForeColor = System.Drawing.Color.DarkGray;
            this.txtTri.OnDisabledState = stateProperties10;
            stateProperties11.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(105)))), ((int)(((byte)(181)))), ((int)(((byte)(255)))));
            stateProperties11.FillColor = System.Drawing.Color.Empty;
            stateProperties11.ForeColor = System.Drawing.Color.Empty;
            stateProperties11.PlaceholderForeColor = System.Drawing.Color.Empty;
            this.txtTri.OnHoverState = stateProperties11;
            stateProperties12.BorderColor = System.Drawing.Color.Silver;
            stateProperties12.FillColor = System.Drawing.Color.White;
            stateProperties12.ForeColor = System.Drawing.Color.Empty;
            stateProperties12.PlaceholderForeColor = System.Drawing.Color.Empty;
            this.txtTri.OnIdleState = stateProperties12;
            this.txtTri.Padding = new System.Windows.Forms.Padding(3);
            this.txtTri.PasswordChar = '\0';
            this.txtTri.PlaceholderForeColor = System.Drawing.Color.Silver;
            this.txtTri.PlaceholderText = "Trier ";
            this.txtTri.ReadOnly = false;
            this.txtTri.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtTri.SelectedText = "";
            this.txtTri.SelectionLength = 0;
            this.txtTri.SelectionStart = 0;
            this.txtTri.ShortcutsEnabled = true;
            this.txtTri.Size = new System.Drawing.Size(181, 39);
            this.txtTri.Style = Bunifu.UI.WinForms.BunifuTextBox._Style.Bunifu;
            this.txtTri.TabIndex = 15;
            this.txtTri.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtTri.TextMarginBottom = 0;
            this.txtTri.TextMarginLeft = 3;
            this.txtTri.TextMarginTop = 1;
            this.txtTri.TextPlaceholder = "Trier ";
            this.txtTri.UseSystemPasswordChar = false;
            this.txtTri.WordWrap = true;
            this.txtTri.TextChanged += new System.EventHandler(this.txtTri_TextChanged);
            // 
            // guna2ShadowPanel1
            // 
            this.guna2ShadowPanel1.BackColor = System.Drawing.Color.Transparent;
            this.guna2ShadowPanel1.Controls.Add(this.label9);
            this.guna2ShadowPanel1.Controls.Add(this.label5);
            this.guna2ShadowPanel1.Controls.Add(this.lblPrenom);
            this.guna2ShadowPanel1.Controls.Add(this.txtTri);
            this.guna2ShadowPanel1.Controls.Add(this.label4);
            this.guna2ShadowPanel1.Controls.Add(this.label3);
            this.guna2ShadowPanel1.Controls.Add(this.lblNom);
            this.guna2ShadowPanel1.Controls.Add(this.label2);
            this.guna2ShadowPanel1.Controls.Add(this.lblClasse);
            this.guna2ShadowPanel1.Controls.Add(this.label1);
            this.guna2ShadowPanel1.Controls.Add(this.lblMatricule);
            this.guna2ShadowPanel1.Controls.Add(this.lblStatut);
            this.guna2ShadowPanel1.Controls.Add(this.cmbClasse);
            this.guna2ShadowPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.guna2ShadowPanel1.FillColor = System.Drawing.Color.White;
            this.guna2ShadowPanel1.Location = new System.Drawing.Point(0, 0);
            this.guna2ShadowPanel1.Name = "guna2ShadowPanel1";
            this.guna2ShadowPanel1.Radius = 10;
            this.guna2ShadowPanel1.ShadowColor = System.Drawing.Color.Black;
            this.guna2ShadowPanel1.ShadowShift = 4;
            this.guna2ShadowPanel1.Size = new System.Drawing.Size(788, 490);
            this.guna2ShadowPanel1.TabIndex = 16;
            // 
            // lblStatut
            // 
            this.lblStatut.AutoSize = true;
            this.lblStatut.BackColor = System.Drawing.Color.White;
            this.lblStatut.Font = new System.Drawing.Font("Constantia", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatut.Location = new System.Drawing.Point(351, 293);
            this.lblStatut.Name = "lblStatut";
            this.lblStatut.Size = new System.Drawing.Size(52, 19);
            this.lblStatut.TabIndex = 13;
            this.lblStatut.Text = "Statut";
            // 
            // lblClasse
            // 
            this.lblClasse.AutoSize = true;
            this.lblClasse.BackColor = System.Drawing.Color.White;
            this.lblClasse.Font = new System.Drawing.Font("Constantia", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblClasse.Location = new System.Drawing.Point(351, 253);
            this.lblClasse.Name = "lblClasse";
            this.lblClasse.Size = new System.Drawing.Size(52, 19);
            this.lblClasse.TabIndex = 13;
            this.lblClasse.Text = "Classe";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.label9.Font = new System.Drawing.Font("Book Antiqua", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(242, 21);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(247, 26);
            this.label9.TabIndex = 16;
            this.label9.Text = "Gestion des Inscriptions";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.White;
            this.label1.Font = new System.Drawing.Font("Constantia", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(223, 291);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(60, 19);
            this.label1.TabIndex = 13;
            this.label1.Text = "Statut :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.White;
            this.label2.Font = new System.Drawing.Font("Constantia", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(223, 124);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(85, 19);
            this.label2.TabIndex = 13;
            this.label2.Text = "Matricule :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.White;
            this.label3.Font = new System.Drawing.Font("Constantia", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(223, 251);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(60, 19);
            this.label3.TabIndex = 13;
            this.label3.Text = "Classe :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.White;
            this.label4.Font = new System.Drawing.Font("Constantia", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(223, 163);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(52, 19);
            this.label4.TabIndex = 13;
            this.label4.Text = "Nom :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.White;
            this.label5.Font = new System.Drawing.Font("Constantia", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(223, 206);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(72, 19);
            this.label5.TabIndex = 13;
            this.label5.Text = "Prenom :";
            // 
            // InscriptionEleve
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(788, 490);
            this.Controls.Add(this.btnAnnuler);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnModifier);
            this.Controls.Add(this.btnInscription);
            this.Controls.Add(this.pictureEleve);
            this.Controls.Add(this.guna2ShadowPanel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "InscriptionEleve";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "InscriptionEleve";
            this.Load += new System.EventHandler(this.InscriptionEleve_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureEleve)).EndInit();
            this.guna2ShadowPanel1.ResumeLayout(false);
            this.guna2ShadowPanel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Elipse guna2Elipse1;
        private Bunifu.UI.WinForms.BunifuPictureBox pictureEleve;
        private Guna.UI2.WinForms.Guna2Button btnAnnuler;
        private Guna.UI2.WinForms.Guna2Button btnModifier;
        private Guna.UI2.WinForms.Guna2Button btnInscription;
        private System.Windows.Forms.Label lblPrenom;
        private System.Windows.Forms.Label lblNom;
        private System.Windows.Forms.Label lblMatricule;
        private Guna.UI2.WinForms.Guna2Button btnClose;
        private Guna.UI2.WinForms.Guna2ComboBox cmbClasse;
        private Bunifu.UI.WinForms.BunifuTextBox txtTri;
        private Guna.UI2.WinForms.Guna2ShadowPanel guna2ShadowPanel1;
        private System.Windows.Forms.Label lblStatut;
        private System.Windows.Forms.Label lblClasse;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
    }
}