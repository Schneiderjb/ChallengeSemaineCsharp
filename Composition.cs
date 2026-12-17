using System;
using System.Collections.Generic;
using System.Text;

namespace ChallengeSemaineC_
{
    public class Composition
    {
        private int quantiteRequise;

        public Composition(int quantiteRequise)
        {
            this.quantiteRequise = quantiteRequise;
        }

        public int RecupererQuantiteRequise()
        {
            return quantiteRequise;
        }
    }
}
