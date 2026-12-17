using System.Data;
using MySql.Data.MySqlClient;

namespace ChallengeSemaineC_
{
    public partial class Form1 : Form
    {
        private int utilisateurIdConnecte;

        public Form1()
        {
            InitializeComponent();
            btnConnexion.Click += btnConnexion_Click;
            btnDeconnexion.Click += btnDeconnexion_Click;
            btnAfficherJouets.Click += btnAfficherJouets_Click;
            btnAfficherFabrications.Click += btnAfficherFabrications_Click;
            btnAvancerStatut.Click += btnAvancerStatut_Click;
        }

        private void btnConnexion_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLogin.Text) || string.IsNullOrWhiteSpace(txtMotDePasse.Text))
            {
                lblStatut.Text = "Saisis ton identifiant et ton mot de passe.";
                return;
            }

            try
            {
                using (MySqlConnection connexion = ConnexionSql.Creer())
                {
                    connexion.Open();
                    string requete = "SELECT u.utilisateur_id, u.utilisateur_login, u.role_id, r.role_libelle FROM utilisateur u INNER JOIN role r ON u.role_id = r.role_id WHERE u.utilisateur_login = @login AND BINARY u.utilisateur_mdp = BINARY @motDePasse";

                    using (MySqlCommand commande = new MySqlCommand(requete, connexion))
                    {
                        commande.Parameters.AddWithValue("@login", txtLogin.Text.Trim());
                        commande.Parameters.AddWithValue("@motDePasse", txtMotDePasse.Text);

                        using (MySqlDataReader lecteur = commande.ExecuteReader())
                        {
                            if (lecteur.Read())
                            {
                                utilisateurIdConnecte = lecteur.GetInt32(lecteur.GetOrdinal("utilisateur_id"));
                                int roleId = lecteur.GetInt32(lecteur.GetOrdinal("role_id"));
                                string login = lecteur.GetString(lecteur.GetOrdinal("utilisateur_login"));
                                string role = lecteur.GetString(lecteur.GetOrdinal("role_libelle"));
                                AfficherEcranConnecte(login, role, roleId);
                            }
                            else
                            {
                                lblStatut.Text = "Identifiant ou mot de passe incorrect.";
                                txtMotDePasse.Clear();
                            }
                        }
                    }
                }
            }
            catch (MySqlException erreur)
            {
                MessageBox.Show("Impossible de vérifier les identifiants : " + erreur.Message);
            }
        }

        private void AfficherEcranConnecte(string login, string role, int roleId)
        {
            lblTitreConnexion.Visible = false;
            lblLogin.Visible = false;
            txtLogin.Visible = false;
            lblMotDePasse.Visible = false;
            txtMotDePasse.Visible = false;
            btnConnexion.Visible = false;
            lblStatut.Visible = false;

            lblUtilisateurConnecte.Text = "Connecté : " + login + " (" + role + ")";
            lblUtilisateurConnecte.Visible = true;
            btnDeconnexion.Visible = true;

            // Tous les rôles peuvent consulter leurs fabrications affectées.
            btnAfficherFabrications.Visible = true;
            btnAfficherJouets.Visible = roleId == 3;
            btnAvancerStatut.Visible = false;
            grilleJouets.Visible = false;
        }

        private void btnDeconnexion_Click(object sender, EventArgs e)
        {
            lblTitreConnexion.Visible = true;
            lblLogin.Visible = true;
            txtLogin.Visible = true;
            lblMotDePasse.Visible = true;
            txtMotDePasse.Visible = true;
            btnConnexion.Visible = true;
            lblStatut.Visible = true;
            lblStatut.Text = "";

            lblUtilisateurConnecte.Visible = false;
            btnDeconnexion.Visible = false;
            btnAfficherJouets.Visible = false;
            btnAfficherFabrications.Visible = false;
            btnAvancerStatut.Visible = false;
            grilleJouets.Visible = false;
            grilleJouets.DataSource = null;
            utilisateurIdConnecte = 0;
            txtMotDePasse.Clear();
        }

        private void btnAfficherFabrications_Click(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection connexion = ConnexionSql.Creer())
                {
                    connexion.Open();
                    string requete = "SELECT d.demande_id, d.demande_rang, d.date_maj, j.jouet_nom, e.etat_id, e.etat_libelle FROM demande d INNER JOIN jouet j ON d.jouet_id = j.jouet_id INNER JOIN etat e ON d.etat_id = e.etat_id WHERE d.utilisateur_id = @utilisateurId AND d.etat_id IN (3, 4, 5) ORDER BY d.date_maj, d.demande_rang";

                    using (MySqlCommand commande = new MySqlCommand(requete, connexion))
                    {
                        commande.Parameters.AddWithValue("@utilisateurId", utilisateurIdConnecte);

                        using (MySqlDataReader lecteur = commande.ExecuteReader())
                        {
                            DataTable tableFabrications = new DataTable();
                            tableFabrications.Load(lecteur);
                            grilleJouets.DataSource = tableFabrications;
                            grilleJouets.Columns["demande_id"].Visible = false;
                            grilleJouets.Columns["etat_id"].Visible = false;
                            grilleJouets.Columns["demande_rang"].HeaderText = "Rang";
                            grilleJouets.Columns["date_maj"].HeaderText = "Dernière mise à jour";
                            grilleJouets.Columns["jouet_nom"].HeaderText = "Jouet";
                            grilleJouets.Columns["etat_libelle"].HeaderText = "Statut";
                            btnAvancerStatut.Visible = true;
                            grilleJouets.Visible = true;
                        }
                    }
                }
            }
            catch (MySqlException erreur)
            {
                MessageBox.Show("Impossible de lire les fabrications : " + erreur.Message);
            }
        }

        private void btnAvancerStatut_Click(object sender, EventArgs e)
        {
            if (grilleJouets.SelectedRows.Count == 0)
            {
                MessageBox.Show("Sélectionne une fabrication dans la liste.");
                return;
            }

            DataGridViewRow ligne = grilleJouets.SelectedRows[0];
            int demandeId = Convert.ToInt32(ligne.Cells["demande_id"].Value);
            int etatActuel = Convert.ToInt32(ligne.Cells["etat_id"].Value);

            if (etatActuel != 3 && etatActuel != 4)
            {
                MessageBox.Show("Cette fabrication ne peut pas avancer davantage.");
                return;
            }

            try
            {
                using (MySqlConnection connexion = ConnexionSql.Creer())
                {
                    connexion.Open();
                    string requete = "UPDATE demande SET etat_id = @nouvelEtat WHERE demande_id = @demandeId AND utilisateur_id = @utilisateurId AND etat_id = @etatActuel";

                    using (MySqlCommand commande = new MySqlCommand(requete, connexion))
                    {
                        commande.Parameters.AddWithValue("@nouvelEtat", etatActuel + 1);
                        commande.Parameters.AddWithValue("@demandeId", demandeId);
                        commande.Parameters.AddWithValue("@utilisateurId", utilisateurIdConnecte);
                        commande.Parameters.AddWithValue("@etatActuel", etatActuel);

                        if (commande.ExecuteNonQuery() == 1)
                        {
                            btnAfficherFabrications_Click(sender, e);
                        }
                        else
                        {
                            MessageBox.Show("La fabrication n'a pas été modifiée. Recharge la liste et réessaie.");
                        }
                    }
                }
            }
            catch (MySqlException erreur)
            {
                MessageBox.Show("Impossible de modifier le statut : " + erreur.Message);
            }
        }

        private void btnAfficherJouets_Click(object sender, EventArgs e)
        {
            btnAvancerStatut.Visible = false;
            grilleJouets.Visible = false;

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
                        lblUtilisateurConnecte.Visible = true;
                        grilleJouets.Visible = true;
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
