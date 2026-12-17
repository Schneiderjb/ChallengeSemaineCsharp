using System;
using System.Collections.Generic;
using System.Text;

namespace ChallengeSemaineC_
{
    public class Atelier
    {
        private int id;
        private string nom;

        public Atelier(int id, string nom)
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
