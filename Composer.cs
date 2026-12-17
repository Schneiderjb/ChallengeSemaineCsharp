using System;
using System.Collections.Generic;
using System.Text;

namespace ChallengeSemaineC_
{
    public class Composer
    {
        private int quantite;
        private Jouet jouet;
        private Materiel materiau;

        public Composer(int quantite, Jouet jouet, Materiel materiau)
        {
            this.quantite = quantite;
            this.jouet = jouet;
            this.materiau = materiau;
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
            return materiau;
        }
    }
}
