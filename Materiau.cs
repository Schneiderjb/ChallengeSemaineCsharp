using System;
using System.Collections.Generic;
using System.Text;

namespace ChallengeSemaineC_
{
    public class Materiau
    {
        private int id;
        private string nom;
        private string unite;
        private int quantiteStock;
        private int seuilMinimal;

        public Materiau(int id, string nom, string unite, int quantiteStock, int seuilMinimal)
        {
            this.id = id;
            this.nom = nom;
            this.unite = unite;
            this.quantiteStock = quantiteStock;
            this.seuilMinimal = seuilMinimal;
        }

        public int RecupererId()
        {
            return id;
        }

        public string RecupererNom()
        {
            return nom;
        }
        public string RecupererUnite()
        {
            return unite;
        }
        public int RecupererQuantiteStock()
        {
            return quantiteStock;
        }
        public int RecupererSeuilMinimal()
        {
            return seuilMinimal;
        }

        public bool EstSousSeuil()
        {
            return quantiteStock < seuilMinimal;
        }
        public void RetirerQuantite(int quantite)
        {
            quantiteStock -= quantite;
        }
        public void Reapprovisionner(int quantite)
        {
            quantiteStock += quantite;
        }
    }
}
