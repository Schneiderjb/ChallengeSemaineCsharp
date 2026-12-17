using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace ChallengeSemaineC_
{
    public class Jouet
    {
        private int id;
        private string nom;
        private string description;
        private string image;
        private int ageMin;
        private int ageMax;
        private Composition composition;
        private Materiau materiau;

        public Jouet(int id, string nom, string description, string image, int ageMin, int ageMax, Composition composition, Materiau materiau)
        {
            this.id = id;
            this.nom = nom;
            this.description = description;
            this.image = image; 
            this.ageMin = ageMin;
            this.ageMax = ageMax;
            this.composition = composition;
            this.materiau = materiau;
        }

        public int RecupererId()
        {
            return id;
        }

        public string RecupererNom()
        {
            return nom;
        }

        public string RecupererDescription()
        {
            return description;
        }

        public string RecupererImage()
        {
            return image;
        }

        public int RecupererAgeMin()
        {
            return ageMin;
        }

        public int RecupererAgeMax()
        {
            return ageMax;
        }
        public Composition RecupererComposition()
        {
            return composition;
        }
        public Materiau RecupererMateriau()
        {
            return materiau;
        }


        public bool EstFabricable()
        {
            if (composition.RecupererQuantiteRequise() <= materiau.RecupererQuantiteStock())
            {
                return true;
            }
            return false;
        }
    }
}
