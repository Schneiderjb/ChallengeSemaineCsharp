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
