namespace TestBunifi.UI
{
    partial class CarteScolaireForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CarteScolaireForm));
            this.guna2Elipse1 = new Guna.UI2.WinForms.Guna2Elipse(this.components);
            this.pictureEleve = new Guna.UI2.WinForms.Guna2CirclePictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblNom = new System.Windows.Forms.Label();
            this.lblMatricule = new System.Windows.Forms.Label();
            this.lblClasse = new System.Windows.Forms.Label();
            this.lblAnnee = new System.Windows.Forms.Label();
            this.pictureLogo = new Guna.UI2.WinForms.Guna2PictureBox();
            this.pictureQR = new Guna.UI2.WinForms.Guna2PictureBox();
            this.pnlFond = new Guna.UI2.WinForms.Guna2ShadowPanel();
            this.btnImprimer = new Guna.UI2.WinForms.Guna2Button();
            this.btnClose = new Guna.UI2.WinForms.Guna2Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureEleve)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureLogo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureQR)).BeginInit();
            this.pnlFond.SuspendLayout();
            this.SuspendLayout();
            // 
            // guna2Elipse1
            // 
            this.guna2Elipse1.BorderRadius = 20;
            this.guna2Elipse1.TargetControl = this;
            // 
            // pictureEleve
            // 
            this.pictureEleve.BackColor = System.Drawing.Color.White;
            this.pictureEleve.Location = new System.Drawing.Point(22, 180);
            this.pictureEleve.Name = "pictureEleve";
            this.pictureEleve.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.pictureEleve.ShadowDecoration.Parent = this.pictureEleve;
            this.pictureEleve.Size = new System.Drawing.Size(124, 111);
            this.pictureEleve.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureEleve.TabIndex = 0;
            this.pictureEleve.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.White;
            this.label1.Font = new System.Drawing.Font("Constantia", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(204, 171);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(41, 15);
            this.label1.TabIndex = 1;
            this.label1.Text = "Nom :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.White;
            this.label2.Font = new System.Drawing.Font("Constantia", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(204, 211);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(68, 15);
            this.label2.TabIndex = 1;
            this.label2.Text = "Matricule :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.White;
            this.label3.Font = new System.Drawing.Font("Constantia", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(204, 251);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(47, 15);
            this.label3.TabIndex = 1;
            this.label3.Text = "Classe :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.White;
            this.label4.Font = new System.Drawing.Font("Constantia", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(204, 287);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(50, 15);
            this.label4.TabIndex = 1;
            this.label4.Text = "Année :";
            // 
            // lblNom
            // 
            this.lblNom.AutoSize = true;
            this.lblNom.BackColor = System.Drawing.Color.White;
            this.lblNom.Font = new System.Drawing.Font("Constantia", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNom.Location = new System.Drawing.Point(300, 172);
            this.lblNom.Name = "lblNom";
            this.lblNom.Size = new System.Drawing.Size(35, 15);
            this.lblNom.TabIndex = 1;
            this.lblNom.Text = "Nom";
            // 
            // lblMatricule
            // 
            this.lblMatricule.AutoSize = true;
            this.lblMatricule.BackColor = System.Drawing.Color.White;
            this.lblMatricule.Font = new System.Drawing.Font("Constantia", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMatricule.Location = new System.Drawing.Point(300, 212);
            this.lblMatricule.Name = "lblMatricule";
            this.lblMatricule.Size = new System.Drawing.Size(62, 15);
            this.lblMatricule.TabIndex = 1;
            this.lblMatricule.Text = "Matricule";
            // 
            // lblClasse
            // 
            this.lblClasse.AutoSize = true;
            this.lblClasse.BackColor = System.Drawing.Color.White;
            this.lblClasse.Font = new System.Drawing.Font("Constantia", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblClasse.Location = new System.Drawing.Point(300, 252);
            this.lblClasse.Name = "lblClasse";
            this.lblClasse.Size = new System.Drawing.Size(41, 15);
            this.lblClasse.TabIndex = 1;
            this.lblClasse.Text = "Classe";
            // 
            // lblAnnee
            // 
            this.lblAnnee.AutoSize = true;
            this.lblAnnee.BackColor = System.Drawing.Color.White;
            this.lblAnnee.Font = new System.Drawing.Font("Constantia", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAnnee.Location = new System.Drawing.Point(300, 288);
            this.lblAnnee.Name = "lblAnnee";
            this.lblAnnee.Size = new System.Drawing.Size(44, 15);
            this.lblAnnee.TabIndex = 1;
            this.lblAnnee.Text = "Année";
            // 
            // pictureLogo
            // 
            this.pictureLogo.BackColor = System.Drawing.Color.White;
            this.pictureLogo.Location = new System.Drawing.Point(187, 26);
            this.pictureLogo.Name = "pictureLogo";
            this.pictureLogo.ShadowDecoration.Parent = this.pictureLogo;
            this.pictureLogo.Size = new System.Drawing.Size(134, 108);
            this.pictureLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureLogo.TabIndex = 2;
            this.pictureLogo.TabStop = false;
            // 
            // pictureQR
            // 
            this.pictureQR.BackColor = System.Drawing.Color.White;
            this.pictureQR.Location = new System.Drawing.Point(12, 26);
            this.pictureQR.Name = "pictureQR";
            this.pictureQR.ShadowDecoration.Parent = this.pictureQR;
            this.pictureQR.Size = new System.Drawing.Size(110, 108);
            this.pictureQR.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureQR.TabIndex = 2;
            this.pictureQR.TabStop = false;
            // 
            // pnlFond
            // 
            this.pnlFond.BackColor = System.Drawing.Color.Transparent;
            this.pnlFond.Controls.Add(this.btnClose);
            this.pnlFond.Controls.Add(this.btnImprimer);
            this.pnlFond.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlFond.FillColor = System.Drawing.Color.White;
            this.pnlFond.Location = new System.Drawing.Point(0, 0);
            this.pnlFond.Name = "pnlFond";
            this.pnlFond.Radius = 5;
            this.pnlFond.ShadowColor = System.Drawing.Color.Black;
            this.pnlFond.ShadowShift = 3;
            this.pnlFond.Size = new System.Drawing.Size(480, 479);
            this.pnlFond.TabIndex = 3;
            // 
            // btnImprimer
            // 
            this.btnImprimer.BackColor = System.Drawing.Color.White;
            this.btnImprimer.BorderRadius = 10;
            this.btnImprimer.CheckedState.Parent = this.btnImprimer;
            this.btnImprimer.CustomImages.Parent = this.btnImprimer;
            this.btnImprimer.FillColor = System.Drawing.Color.Blue;
            this.btnImprimer.Font = new System.Drawing.Font("Constantia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnImprimer.ForeColor = System.Drawing.Color.White;
            this.btnImprimer.HoverState.Parent = this.btnImprimer;
            this.btnImprimer.Image = ((System.Drawing.Image)(resources.GetObject("btnImprimer.Image")));
            this.btnImprimer.Location = new System.Drawing.Point(56, 388);
            this.btnImprimer.Name = "btnImprimer";
            this.btnImprimer.ShadowDecoration.Parent = this.btnImprimer;
            this.btnImprimer.Size = new System.Drawing.Size(153, 45);
            this.btnImprimer.TabIndex = 12;
            this.btnImprimer.Text = "Imrpimer";
            this.btnImprimer.Click += new System.EventHandler(this.btnImprimer_Click_1);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.White;
            this.btnClose.BorderRadius = 10;
            this.btnClose.CheckedState.Parent = this.btnClose;
            this.btnClose.CustomImages.Parent = this.btnClose;
            this.btnClose.FillColor = System.Drawing.Color.Red;
            this.btnClose.Font = new System.Drawing.Font("Constantia", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.HoverState.Parent = this.btnClose;
            this.btnClose.Location = new System.Drawing.Point(281, 388);
            this.btnClose.Name = "btnClose";
            this.btnClose.ShadowDecoration.Parent = this.btnClose;
            this.btnClose.Size = new System.Drawing.Size(147, 45);
            this.btnClose.TabIndex = 13;
            this.btnClose.Text = "Fermer";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // CarteScolaireForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(480, 479);
            this.Controls.Add(this.pictureQR);
            this.Controls.Add(this.pictureLogo);
            this.Controls.Add(this.lblAnnee);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.lblClasse);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.lblMatricule);
            this.Controls.Add(this.lblNom);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pictureEleve);
            this.Controls.Add(this.pnlFond);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "CarteScolaireForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "CarteScolaireForm";
            this.Load += new System.EventHandler(this.CarteScolaireForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureEleve)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureLogo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureQR)).EndInit();
            this.pnlFond.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Elipse guna2Elipse1;
        private Guna.UI2.WinForms.Guna2CirclePictureBox pictureEleve;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblAnnee;
        private System.Windows.Forms.Label lblClasse;
        private System.Windows.Forms.Label lblMatricule;
        private System.Windows.Forms.Label lblNom;
        private Guna.UI2.WinForms.Guna2PictureBox pictureLogo;
        private Guna.UI2.WinForms.Guna2PictureBox pictureQR;
        private Guna.UI2.WinForms.Guna2ShadowPanel pnlFond;
        private Guna.UI2.WinForms.Guna2Button btnImprimer;
        private Guna.UI2.WinForms.Guna2Button btnClose;
    }
}