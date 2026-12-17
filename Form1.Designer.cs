namespace ChallengeSemaineC_
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private Button btnTesterConnexion;
        private Button btnAfficherJouets;
        private Label lblStatutConnexion;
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
            btnTesterConnexion = new Button();
            btnAfficherJouets = new Button();
            lblStatutConnexion = new Label();
            grilleJouets = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)grilleJouets).BeginInit();
            SuspendLayout();
            // 
            // btnTesterConnexion
            // 
            btnTesterConnexion.Location = new Point(30, 25);
            btnTesterConnexion.Name = "btnTesterConnexion";
            btnTesterConnexion.Size = new Size(160, 35);
            btnTesterConnexion.TabIndex = 0;
            btnTesterConnexion.Text = "Tester la connexion";
            btnTesterConnexion.UseVisualStyleBackColor = true;
            // 
            // btnAfficherJouets
            // 
            btnAfficherJouets.Location = new Point(210, 25);
            btnAfficherJouets.Name = "btnAfficherJouets";
            btnAfficherJouets.Size = new Size(160, 35);
            btnAfficherJouets.TabIndex = 1;
            btnAfficherJouets.Text = "Afficher les jouets";
            btnAfficherJouets.UseVisualStyleBackColor = true;
            // 
            // lblStatutConnexion
            // 
            lblStatutConnexion.AutoSize = true;
            lblStatutConnexion.Location = new Point(30, 75);
            lblStatutConnexion.Name = "lblStatutConnexion";
            lblStatutConnexion.Size = new Size(0, 15);
            lblStatutConnexion.TabIndex = 2;
            lblStatutConnexion.Text = "Clique sur un bouton pour commencer.";
            // 
            // grilleJouets
            // 
            grilleJouets.AllowUserToAddRows = false;
            grilleJouets.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grilleJouets.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grilleJouets.Location = new Point(30, 110);
            grilleJouets.Name = "grilleJouets";
            grilleJouets.ReadOnly = true;
            grilleJouets.RowHeadersWidth = 51;
            grilleJouets.Size = new Size(740, 300);
            grilleJouets.TabIndex = 3;
            // 
            // Form1
            // 
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(grilleJouets);
            Controls.Add(lblStatutConnexion);
            Controls.Add(btnAfficherJouets);
            Controls.Add(btnTesterConnexion);
            Name = "Form1";
            Text = "Gestion des jouets";
            ((System.ComponentModel.ISupportInitialize)grilleJouets).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}
