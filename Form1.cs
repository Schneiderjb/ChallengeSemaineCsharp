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
                    string requete = "SELECT jouet_id, jouet_nom, jouet_description, jouet_image, categorie_id, tranche_id FROM jouet ORDER BY jouet_nom";

                    using (MySqlCommand commande = new MySqlCommand(requete, connexion))
                    using (MySqlDataReader lecteur = commande.ExecuteReader())
                    {
                        DataTable tableJouets = new DataTable();
                        tableJouets.Load(lecteur);
                        grilleJouets.DataSource = tableJouets;
                        grilleJouets.Columns["jouet_id"].HeaderText = "ID";
                        grilleJouets.Columns["jouet_nom"].HeaderText = "Nom";
                        grilleJouets.Columns["jouet_description"].HeaderText = "Description";
                        grilleJouets.Columns["jouet_image"].HeaderText = "Image";
                        grilleJouets.Columns["categorie_id"].HeaderText = "ID catégorie";
                        grilleJouets.Columns["tranche_id"].HeaderText = "ID tranche d'âge";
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
