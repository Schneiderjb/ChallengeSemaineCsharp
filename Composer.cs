using System;
using System.Collections.Generic;
using System.Text;

namespace ChallengeSemaineC_
{
    public class Composer
    {
        private int quantite;
        private Jouet jouet;
        private Materiel materiel;

        public Composer(int quantite, Jouet jouet, Materiel materiel)
        {
            this.quantite = quantite;
            this.jouet = jouet;
            this.materiel = materiel;
        }

        public int RecupererQuantiteRequise()
        {
            return quantite;
        }
        public Jouet RecupererJouet()
        {
            return jouet;
        }
        public Materiel RecupererMateriau()
        {
            return materiel;
        }
    }
}
