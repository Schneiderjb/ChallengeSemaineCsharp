namespace ChallengeSemaineC_
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            btnTesterConnexion.Click += btnTesterConnexion_Click;
        }

        private void btnTesterConnexion_Click(object sender, EventArgs e)
        {
            if (ConnexionSql.Tester())
            {
                lblStatutConnexion.Text = "Connexion à la base de données réussie.";
            }
            else
            {
                lblStatutConnexion.Text = "Connexion impossible. Vérifie que MySQL est démarré.";
            }
        }
    }
}
