namespace ChallengeSemaineC_
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private Label lblTitreConnexion;
        private Label lblLogin;
        private TextBox txtLogin;
        private Label lblMotDePasse;
        private TextBox txtMotDePasse;
        private Button btnConnexion;
        private Label lblStatut;
        private Label lblUtilisateurConnecte;
        private Button btnDeconnexion;
        private Button btnAfficherJouets;
        private Button btnAfficherFabrications;
        private Button btnAvancerStatut;
        private Button btnAfficherDemandesValidees;
        private Button btnMettreEnFabrication;
        private Label lblLutin;
        private ComboBox cmbLutin;
        private DataGridView grilleJouets;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            lblTitreConnexion = new Label();
            lblLogin = new Label();
            txtLogin = new TextBox();
            lblMotDePasse = new Label();
            txtMotDePasse = new TextBox();
            btnConnexion = new Button();
            lblStatut = new Label();
            lblUtilisateurConnecte = new Label();
            btnDeconnexion = new Button();
            btnAfficherJouets = new Button();
            btnAfficherFabrications = new Button();
            btnAvancerStatut = new Button();
            btnAfficherDemandesValidees = new Button();
            btnMettreEnFabrication = new Button();
            lblLutin = new Label();
            cmbLutin = new ComboBox();
            grilleJouets = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)grilleJouets).BeginInit();
            SuspendLayout();
            // 
            // lblTitreConnexion
            // 
            lblTitreConnexion.AutoSize = true;
            lblTitreConnexion.Font = new Font("Segoe UI", 16F);
            lblTitreConnexion.Location = new Point(300, 45);
            lblTitreConnexion.Name = "lblTitreConnexion";
            lblTitreConnexion.Size = new Size(194, 30);
            lblTitreConnexion.TabIndex = 0;
            lblTitreConnexion.Text = "Connexion au compte";
            // 
            // lblLogin
            // 
            lblLogin.AutoSize = true;
            lblLogin.Location = new Point(250, 110);
            lblLogin.Name = "lblLogin";
            lblLogin.Size = new Size(51, 15);
            lblLogin.TabIndex = 1;
            lblLogin.Text = "Identifiant";
            // 
            // txtLogin
            // 
            txtLogin.Location = new Point(250, 130);
            txtLogin.Name = "txtLogin";
            txtLogin.Size = new Size(300, 23);
            txtLogin.TabIndex = 2;
            // 
            // lblMotDePasse
            // 
            lblMotDePasse.AutoSize = true;
            lblMotDePasse.Location = new Point(250, 175);
            lblMotDePasse.Name = "lblMotDePasse";
            lblMotDePasse.Size = new Size(84, 15);
            lblMotDePasse.TabIndex = 3;
            lblMotDePasse.Text = "Mot de passe";
            // 
            // txtMotDePasse
            // 
            txtMotDePasse.Location = new Point(250, 195);
            txtMotDePasse.Name = "txtMotDePasse";
            txtMotDePasse.Size = new Size(300, 23);
            txtMotDePasse.TabIndex = 4;
            txtMotDePasse.UseSystemPasswordChar = true;
            // 
            // btnConnexion
            // 
            btnConnexion.Location = new Point(250, 240);
            btnConnexion.Name = "btnConnexion";
            btnConnexion.Size = new Size(300, 35);
            btnConnexion.TabIndex = 5;
            btnConnexion.Text = "Se connecter";
            btnConnexion.UseVisualStyleBackColor = true;
            // 
            // lblStatut
            // 
            lblStatut.AutoSize = true;
            lblStatut.ForeColor = Color.DarkRed;
            lblStatut.Location = new Point(250, 290);
            lblStatut.Name = "lblStatut";
            lblStatut.Size = new Size(0, 15);
            lblStatut.TabIndex = 6;
            // 
            // lblUtilisateurConnecte
            // 
            lblUtilisateurConnecte.AutoSize = true;
            lblUtilisateurConnecte.Location = new Point(30, 30);
            lblUtilisateurConnecte.Name = "lblUtilisateurConnecte";
            lblUtilisateurConnecte.Size = new Size(0, 15);
            lblUtilisateurConnecte.TabIndex = 7;
            lblUtilisateurConnecte.Visible = false;
            // 
            // btnDeconnexion
            // 
            btnDeconnexion.Location = new Point(650, 20);
            btnDeconnexion.Name = "btnDeconnexion";
            btnDeconnexion.Size = new Size(120, 35);
            btnDeconnexion.TabIndex = 8;
            btnDeconnexion.Text = "Se déconnecter";
            btnDeconnexion.UseVisualStyleBackColor = true;
            btnDeconnexion.Visible = false;
            // 
            // btnAfficherJouets
            // 
            btnAfficherJouets.Location = new Point(30, 75);
            btnAfficherJouets.Name = "btnAfficherJouets";
            btnAfficherJouets.Size = new Size(160, 35);
            btnAfficherJouets.TabIndex = 9;
            btnAfficherJouets.Text = "Afficher le catalogue";
            btnAfficherJouets.UseVisualStyleBackColor = true;
            btnAfficherJouets.Visible = false;
            // 
            // btnAfficherFabrications
            // 
            btnAfficherFabrications.Location = new Point(210, 75);
            btnAfficherFabrications.Name = "btnAfficherFabrications";
            btnAfficherFabrications.Size = new Size(180, 35);
            btnAfficherFabrications.TabIndex = 10;
            btnAfficherFabrications.Text = "Mes fabrications";
            btnAfficherFabrications.UseVisualStyleBackColor = true;
            btnAfficherFabrications.Visible = false;
            // 
            // btnAvancerStatut
            // 
            btnAvancerStatut.Location = new Point(410, 75);
            btnAvancerStatut.Name = "btnAvancerStatut";
            btnAvancerStatut.Size = new Size(180, 35);
            btnAvancerStatut.TabIndex = 11;
            btnAvancerStatut.Text = "Faire avancer le statut";
            btnAvancerStatut.UseVisualStyleBackColor = true;
            btnAvancerStatut.Visible = false;
            // 
            // btnAfficherDemandesValidees
            // 
            btnAfficherDemandesValidees.Location = new Point(610, 75);
            btnAfficherDemandesValidees.Name = "btnAfficherDemandesValidees";
            btnAfficherDemandesValidees.Size = new Size(160, 35);
            btnAfficherDemandesValidees.TabIndex = 12;
            btnAfficherDemandesValidees.Text = "Demandes validées";
            btnAfficherDemandesValidees.UseVisualStyleBackColor = true;
            btnAfficherDemandesValidees.Visible = false;
            // 
            // lblLutin
            // 
            lblLutin.AutoSize = true;
            lblLutin.Location = new Point(30, 125);
            lblLutin.Name = "lblLutin";
            lblLutin.Size = new Size(38, 15);
            lblLutin.TabIndex = 13;
            lblLutin.Text = "Lutin :";
            lblLutin.Visible = false;
            // 
            // cmbLutin
            // 
            cmbLutin.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbLutin.Location = new Point(80, 122);
            cmbLutin.Name = "cmbLutin";
            cmbLutin.Size = new Size(180, 23);
            cmbLutin.TabIndex = 14;
            cmbLutin.Visible = false;
            // 
            // btnMettreEnFabrication
            // 
            btnMettreEnFabrication.Location = new Point(270, 117);
            btnMettreEnFabrication.Name = "btnMettreEnFabrication";
            btnMettreEnFabrication.Size = new Size(180, 35);
            btnMettreEnFabrication.TabIndex = 15;
            btnMettreEnFabrication.Text = "Mettre en fabrication";
            btnMettreEnFabrication.UseVisualStyleBackColor = true;
            btnMettreEnFabrication.Visible = false;
            // 
            // grilleJouets
            // 
            grilleJouets.AllowUserToAddRows = false;
            grilleJouets.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grilleJouets.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grilleJouets.Location = new Point(30, 165);
            grilleJouets.Name = "grilleJouets";
            grilleJouets.ReadOnly = true;
            grilleJouets.RowHeadersWidth = 51;
            grilleJouets.Size = new Size(740, 245);
            grilleJouets.TabIndex = 12;
            grilleJouets.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grilleJouets.MultiSelect = false;
            grilleJouets.Visible = false;
            // 
            // Form1
            // 
            AcceptButton = btnConnexion;
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(grilleJouets);
            Controls.Add(btnMettreEnFabrication);
            Controls.Add(cmbLutin);
            Controls.Add(lblLutin);
            Controls.Add(btnAfficherDemandesValidees);
            Controls.Add(btnAvancerStatut);
            Controls.Add(btnAfficherFabrications);
            Controls.Add(btnAfficherJouets);
            Controls.Add(btnDeconnexion);
            Controls.Add(lblUtilisateurConnecte);
            Controls.Add(lblStatut);
            Controls.Add(btnConnexion);
            Controls.Add(txtMotDePasse);
            Controls.Add(lblMotDePasse);
            Controls.Add(txtLogin);
            Controls.Add(lblLogin);
            Controls.Add(lblTitreConnexion);
            Name = "Form1";
            Text = "Gestion des jouets";
            ((System.ComponentModel.ISupportInitialize)grilleJouets).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}
