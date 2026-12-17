namespace ChallengeSemaineC_
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private Button btnTesterConnexion;
        private Label lblStatutConnexion;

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
            lblStatutConnexion = new Label();
            SuspendLayout();
            // 
            // btnTesterConnexion
            // 
            btnTesterConnexion.Location = new Point(30, 30);
            btnTesterConnexion.Name = "btnTesterConnexion";
            btnTesterConnexion.Size = new Size(160, 35);
            btnTesterConnexion.TabIndex = 0;
            btnTesterConnexion.Text = "Tester la connexion";
            btnTesterConnexion.UseVisualStyleBackColor = true;
            // 
            // lblStatutConnexion
            // 
            lblStatutConnexion.AutoSize = true;
            lblStatutConnexion.Location = new Point(30, 85);
            lblStatutConnexion.Name = "lblStatutConnexion";
            lblStatutConnexion.Size = new Size(0, 15);
            lblStatutConnexion.TabIndex = 1;
            lblStatutConnexion.Text = "Clique sur le bouton pour tester la base de données.";
            // 
            // Form1
            // 
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblStatutConnexion);
            Controls.Add(btnTesterConnexion);
            Name = "Form1";
            Text = "Gestion des jouets";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}
