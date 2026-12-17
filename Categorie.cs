using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace ChallengeSemaineC_
{
    public class Categorie
    {
        private int id;
        private string libelle;

        public Categorie(int id, string libelle)
        {
            this.id = id;
            this.libelle = libelle;
        }
        public Categorie(int id)
        {
            using (MySqlConnection cnx = ConnexionSql.Creer())
            {
                cnx.Open();

                string sql = "SELECT id, libelle FROM categorie ORDER BY libelle";

                using (MySqlCommand cmd = new MySqlCommand(sql, cnx))
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    // Read() passe à la ligne suivante, et renvoie false quand il n'y en a plus.
                    while (reader.Read())
                    {
                        Categorie c = new Categorie(reader.GetInt32("id"), reader.GetString("libelle"));
                        categories.Add(c);
                    }
                }
            }
        }

        public int RecupererId()
        {
            return id;
        }

        public string RecupererLibelle()
        {
            return libelle;
        }
    }
}
