using System.Data;
using MySql.Data.MySqlClient;

namespace ChallengeSemaineC_
{
    public partial class Form1 : Form
    {
        private int utilisateurIdConnecte;
        private int roleIdConnecte;

        public Form1()
        {
            InitializeComponent();
            btnConnexion.Click += btnConnexion_Click;
            btnDeconnexion.Click += btnDeconnexion_Click;
            btnAfficherJouets.Click += btnAfficherJouets_Click;
            btnAfficherFabrications.Click += btnAfficherFabrications_Click;
            btnAvancerStatut.Click += btnAvancerStatut_Click;
            btnAfficherDemandesValidees.Click += btnAfficherDemandesValidees_Click;
            btnMettreEnFabrication.Click += btnMettreEnFabrication_Click;
            grilleJouets.SelectionChanged += grilleJouets_SelectionChanged;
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
            roleIdConnecte = roleId;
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
            btnAfficherDemandesValidees.Visible = roleId == 2 || roleId == 3;
            lblLutin.Visible = roleId == 2 || roleId == 3;
            cmbLutin.Visible = roleId == 2 || roleId == 3;
            btnMettreEnFabrication.Visible = roleId == 2 || roleId == 3;
            btnAvancerStatut.Visible = false;
            grilleJouets.Visible = false;

            if (roleId == 2 || roleId == 3)
            {
                ChargerListeLutins();
            }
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
            btnAfficherDemandesValidees.Visible = false;
            lblLutin.Visible = false;
            cmbLutin.Visible = false;
            btnMettreEnFabrication.Visible = false;
            btnAvancerStatut.Visible = false;
            grilleJouets.Visible = false;
            grilleJouets.DataSource = null;
            utilisateurIdConnecte = 0;
            roleIdConnecte = 0;
            txtMotDePasse.Clear();
        }

        private void btnAfficherFabrications_Click(object sender, EventArgs e)
        {
            btnMettreEnFabrication.Visible = false;
            btnAvancerStatut.Visible = true;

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
                            btnAvancerStatut.Enabled = false;
                            grilleJouets.DataSource = tableFabrications;
                            grilleJouets.Columns["demande_id"].Visible = false;
                            grilleJouets.Columns["etat_id"].Visible = false;
                            grilleJouets.Columns["demande_rang"].HeaderText = "Rang";
                            grilleJouets.Columns["date_maj"].HeaderText = "Dernière mise à jour";
                            grilleJouets.Columns["jouet_nom"].HeaderText = "Jouet";
                            grilleJouets.Columns["etat_libelle"].HeaderText = "Statut";
                            btnAvancerStatut.Visible = true;
                            grilleJouets.ClearSelection();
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

        private void grilleJouets_SelectionChanged(object sender, EventArgs e)
        {
            if (!btnAvancerStatut.Visible || grilleJouets.SelectedRows.Count == 0 || !grilleJouets.Columns.Contains("etat_id"))
            {
                btnAvancerStatut.Enabled = false;
                return;
            }

            int etatActuel = Convert.ToInt32(grilleJouets.SelectedRows[0].Cells["etat_id"].Value);
            btnAvancerStatut.Enabled = etatActuel == 3 || etatActuel == 4;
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
                int lignesModifiees;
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
                        lignesModifiees = commande.ExecuteNonQuery();
                    }
                }

                if (lignesModifiees == 1)
                {
                    btnAfficherFabrications_Click(sender, e);
                }
                else
                {
                    MessageBox.Show("La fabrication n'a pas été modifiée. Recharge la liste et réessaie.");
                }
            }
            catch (MySqlException erreur)
            {
                MessageBox.Show("Impossible de modifier le statut : " + erreur.Message);
            }
        }

        private void ChargerListeLutins()
        {
            try
            {
                cmbLutin.Items.Clear();

                using (MySqlConnection connexion = ConnexionSql.Creer())
                {
                    connexion.Open();
                    string requete = "SELECT utilisateur_id, utilisateur_login FROM utilisateur WHERE role_id = 1 ORDER BY utilisateur_login";

                    using (MySqlCommand commande = new MySqlCommand(requete, connexion))
                    using (MySqlDataReader lecteur = commande.ExecuteReader())
                    {
                        while (lecteur.Read())
                        {
                            cmbLutin.Items.Add(new ElementUtilisateur(
                                lecteur.GetInt32(lecteur.GetOrdinal("utilisateur_id")),
                                lecteur.GetString(lecteur.GetOrdinal("utilisateur_login"))));
                        }
                    }
                }

                if (cmbLutin.Items.Count > 0)
                {
                    cmbLutin.SelectedIndex = 0;
                }
                else
                {
                    MessageBox.Show("Aucun compte lutin fabricant n'a été trouvé dans la base.");
                }
            }
            catch (MySqlException erreur)
            {
                MessageBox.Show("Impossible de charger la liste des lutins : " + erreur.Message);
            }
        }

        private void btnAfficherDemandesValidees_Click(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection connexion = ConnexionSql.Creer())
                {
                    connexion.Open();
                    string requete = "SELECT d.demande_id, d.demande_rang, d.date_maj, j.jouet_nom, d.etat_id FROM demande d INNER JOIN jouet j ON d.jouet_id = j.jouet_id WHERE d.etat_id = 2 ORDER BY d.date_maj, d.demande_rang";

                    using (MySqlCommand commande = new MySqlCommand(requete, connexion))
                    using (MySqlDataReader lecteur = commande.ExecuteReader())
                    {
                        DataTable tableDemandes = new DataTable();
                        tableDemandes.Load(lecteur);
                        btnAvancerStatut.Visible = false;
                        btnAvancerStatut.Enabled = false;
                        btnMettreEnFabrication.Visible = tableDemandes.Rows.Count > 0;
                        grilleJouets.DataSource = tableDemandes;
                        grilleJouets.Columns["demande_id"].Visible = false;
                        grilleJouets.Columns["etat_id"].Visible = false;
                        grilleJouets.Columns["demande_rang"].HeaderText = "Rang";
                        grilleJouets.Columns["date_maj"].HeaderText = "Date";
                        grilleJouets.Columns["jouet_nom"].HeaderText = "Jouet à fabriquer";
                        grilleJouets.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                        grilleJouets.MultiSelect = false;
                        grilleJouets.ClearSelection();
                        grilleJouets.Visible = true;

                        if (tableDemandes.Rows.Count == 0)
                        {
                            MessageBox.Show("Aucune demande validée à affecter. Il faut d'abord une demande avec le statut 'Validé par le Père Noël'.");
                        }
                    }
                }
            }
            catch (MySqlException erreur)
            {
                MessageBox.Show("Impossible de lire les demandes validées : " + erreur.Message);
            }
        }

        private void btnMettreEnFabrication_Click(object sender, EventArgs e)
        {
            if (grilleJouets.DataSource == null || grilleJouets.SelectedRows.Count == 0)
            {
                MessageBox.Show("Sélectionne une demande validée dans la liste.");
                return;
            }

            if (cmbLutin.SelectedItem == null)
            {
                MessageBox.Show("Sélectionne un lutin fabricant.");
                return;
            }

            DataGridViewRow ligne = grilleJouets.SelectedRows[0];
            int demandeId = Convert.ToInt32(ligne.Cells["demande_id"].Value);
            ElementUtilisateur lutin = (ElementUtilisateur)cmbLutin.SelectedItem;

            try
            {
                int lignesModifiees;
                using (MySqlConnection connexion = ConnexionSql.Creer())
                {
                    connexion.Open();
                    string requete = "UPDATE demande SET etat_id = 3, utilisateur_id = @lutinId WHERE demande_id = @demandeId AND etat_id = 2";

                    using (MySqlCommand commande = new MySqlCommand(requete, connexion))
                    {
                        commande.Parameters.AddWithValue("@lutinId", lutin.Id);
                        commande.Parameters.AddWithValue("@demandeId", demandeId);
                        lignesModifiees = commande.ExecuteNonQuery();
                    }
                }

                if (lignesModifiees == 1)
                {
                    lblUtilisateurConnecte.Text = "Fabrication lancée et affectée à " + lutin.Login + ".";
                    btnAfficherDemandesValidees_Click(sender, e);
                }
                else
                {
                    MessageBox.Show("La demande n'a pas été modifiée. Vérifie qu'elle est toujours validée.");
                }
            }
            catch (MySqlException erreur)
            {
                MessageBox.Show("Impossible de lancer la fabrication : " + erreur.Message);
            }
        }

        private sealed class ElementUtilisateur
        {
            public int Id;
            public string Login;

            public ElementUtilisateur(int id, string login)
            {
                Id = id;
                Login = login;
            }

            public override string ToString()
            {
                return Login;
            }
        }

        private void btnAfficherJouets_Click(object sender, EventArgs e)
        {
            btnAvancerStatut.Visible = false;
            btnMettreEnFabrication.Visible = false;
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
