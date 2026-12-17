using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace ChallengeSemaineC_
{
    public class Atelier
    {
        private int id;
        private string nom;
        private Categorie categorie;

        public Atelier(int id, string nom, Categorie categorie)
        {
            this.id = id;
            this.nom = nom;
            this.categorie = categorie;
        }
        public Atelier(int id)
        {
            using (MySqlConnection cnx = ConnexionSql.Creer())
            {
                cnx.Open();

                string sql = "SELECT id, nom FROM atelier ORDER BY nom";

                using (MySqlCommand cmd = new MySqlCommand(sql, cnx))
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    // Read() passe à la ligne suivante, et renvoie false quand il n'y en a plus.
                    while (reader.Read())
                    {
                        Atelier a = new Atelier(reader.GetInt32("id"), reader.GetString("nom"));
                        ateliers.Add(a);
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
    }
}
