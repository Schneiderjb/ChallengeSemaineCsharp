using System;
using System.Collections.Generic;
using System.Text;

namespace ChallengeSemaineC_
{
    public class Categorie
    {
        private int id;
        private string nom;

        public Categorie(int id, string nom)
        {
            this.id = id;
            this.nom = nom;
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
