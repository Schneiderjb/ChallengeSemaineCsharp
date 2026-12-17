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
        
        public int RecupererId()
        {
            return id;
        }

        public string RecupererNom()
        {
            return nom;
        }

        public Categorie RecupererCategorie()
        {
            return categorie;
        }
    }
}
