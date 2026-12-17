using System;
using System.Collections.Generic;
using System.Text;

namespace ChallengeSemaineC_
{
    public class Etat
    {
        private int id;
        private string libelle;
        private int ordre;

        public Etat(int id, string libelle, int ordre)
        {
            this.id = id;
            this.libelle = libelle;
            this.ordre = ordre;
        }

        public int RecupererId()
        {
            return id;
        }
        public string RecupererLibelle()
        {
            return libelle;
        }
        public int RecupererOrdre()
        {
            return ordre;
        }
    }
}
