using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace ChallengeSemaineC_
{
    public class Jouet
    {
        private int id;
        private string nom;
        private string description;
        private string image;
        private int ageMin;
        private int ageMax;
        private Categorie categorie;
        private Materiel materiau;

        public Jouet(int id, string nom, string description, string image, int ageMin, int ageMax, Categorie categorie, Materiel materiau)
        {
            this.id = id;
            this.nom = nom;
            this.description = description;
            this.image = image; 
            this.ageMin = ageMin;
            this.ageMax = ageMax;
            this.categorie = categorie;
            this.materiau = materiau;
        }
        public Jouet(int id)
        {
            using (MySqlConnection cnx = ConnexionSql.Creer())
            {
                cnx.Open();

                string sql = "SELECT id, nom, description, image, ageMin, ageMax, categorie, materiau FROM jouet ORDER BY nom";

                using (MySqlCommand cmd = new MySqlCommand(sql, cnx))
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    // Read() passe à la ligne suivante, et renvoie false quand il n'y en a plus.
                    while (reader.Read())
                    {
                        Jouet j = new Jouet(reader.GetInt32("id"), reader.GetString("nom"), reader.GetString("description"), reader.GetString("image"), reader.GetInt32("ageMin"), reader.GetInt32("ageMax"), reader.GetCategorie("categorie"), reader.GetMateriau("materiau"));
                        jouets.Add(j);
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

        public string RecupererDescription()
        {
            return description;
        }

        public string RecupererImage()
        {
            return image;
        }

        public int RecupererAgeMin()
        {
            return ageMin;
        }

        public int RecupererAgeMax()
        {
            return ageMax;
        }
        public Categorie RecupererCategorie()
        {
            return categorie;
        }
        public Materiel RecupererMateriau()
        {
            return materiau;
        }


        public bool EstFabricable()
        {
            if (composition.RecupererQuantiteRequise() <= materiau.RecupererQuantiteStock())
            {
                return true;
            }
            return false;
        }
    }
}
