using System;
using System.Collections.Generic;
using System.Text;

namespace ChallengeSemaineC_
{
    public class Tranche_age
    {
        private int id;
        private string libelle;
        private int age_min;
        private int age_max;

        public Tranche_age(int id, string libelle, int age_min, int age_max)
        {
            this.id = id;
            this.libelle = libelle;
            this.age_min = age_min;
            this.age_max = age_max;
        }

        public int RecupererId()
        {
            return id;
        }

        public string RecupererLibelle()
        {
            return libelle;
        }

        public int RecupererAgeMin()
        {
            return age_min;
        }

        public int RecupererAgeMax()
        {
            return age_max;
        }
    }
}
