using System;
using System.Collections.Generic;
using System.Text;

namespace ChallengeSemaineC_
{
    public class Role
    {
        private int id;
        private string libelle;

        public Role(int id, string libelle)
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
