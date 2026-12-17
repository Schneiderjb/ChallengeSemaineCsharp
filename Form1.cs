using System.Data;
using MySql.Data.MySqlClient;

namespace ChallengeSemaineC_
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            btnTesterConnexion.Click += btnTesterConnexion_Click;
            btnAfficherJouets.Click += btnAfficherJouets_Click;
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

        private void btnAfficherJouets_Click(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection connexion = ConnexionSql.Creer())
                {
                    connexion.Open();
                    string requete = "SELECT * FROM jouet ORDER BY jouet_nom";

                    using (MySqlDataAdapter adaptateur = new MySqlDataAdapter(requete, connexion))
                    {
                        DataTable tableJouets = new DataTable();
                        adaptateur.Fill(tableJouets);
                        grilleJouets.DataSource = tableJouets;
                        lblStatutConnexion.Text = tableJouets.Rows.Count + " jouet(s) affiché(s).";
                    }
                }
            }
            catch (MySqlException erreur)
            {
                MessageBox.Show("Impossible de lire la table des jouets : " + erreur.Message);
            }
        }
    }
}
