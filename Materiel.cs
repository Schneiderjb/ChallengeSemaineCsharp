using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace ChallengeSemaineC_
{
    public class Materiel
    {
        private int id;
        private string nom;
        private int stock;
        private string unite;
        private int seuil_min;

        public Materiel(int id, string nom, string unite, int stock, int seuil_min)
        {
            this.id = id;
            this.nom = nom;
            this.unite = unite;
            this.stock = stock;
            this.seuil_min = seuil_min;
        }
        public Materiel(int id)
        {
            using (MySqlConnection cnx = ConnexionSql.Creer())
            {
                cnx.Open();

                string sql = "SELECT id, nom, unite, stock, seuil_min FROM materiau ORDER BY nom";

                using (MySqlCommand cmd = new MySqlCommand(sql, cnx))
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    // Read() passe à la ligne suivante, et renvoie false quand il n'y en a plus.
                    while (reader.Read())
                    {
                        Materiel m = new Materiel(reader.GetInt32("id"), reader.GetString("nom"), reader.GetString("unite"), reader.GetInt32("stock"), reader.GetInt32("seuil_min"));
                        materiaux.Add(m);
                    }
                }
            }
        }

        public int RecupererId()
        {
            return id;
        }

        public string RecupererNom()
        {
            return nom;
        }
        public string RecupererUnite()
        {
            return unite;
        }
        public int RecupererQuantiteStock()
        {
            return stock;
        }
        public int RecupererSeuilMinimal()
        {
            return seuil_min;
        }

        public bool EstSousSeuil()
        {
            return stock < seuil_min;
        }
        public void RetirerQuantite(int quantite)
        {
            stock -= quantite;
        }
        public void Reapprovisionner(int quantite)
        {
            stock += quantite;
        }
    }
}
