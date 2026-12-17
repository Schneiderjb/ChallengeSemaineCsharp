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
        private Tranche_age trancheAge;

        public Jouet(int id, string nom, string description, string image, int ageMin, int ageMax, Categorie categorie, Tranche_age trancheAge)
        {
            this.id = id;
            this.nom = nom;
            this.description = description;
            this.image = image; 
            this.ageMin = ageMin;
            this.ageMax = ageMax;
            this.categorie = categorie;
            this.trancheAge = trancheAge;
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
        public Tranche_age RecupererTrancheAge()
        {
            return trancheAge;
        }
    }
}
