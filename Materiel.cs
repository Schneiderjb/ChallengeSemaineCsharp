using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace ChallengeSemaineC_
{
    public class Materiel
    {
        private int id;
        private string nom;
        private int stock;
        private string unite;
        private int seuil_min;

        public Materiel(int id, string nom, int stock, string unite, int seuil_min)
        {
            this.id = id;
            this.nom = nom;
            this.stock = stock;
            this.unite = unite;
            this.seuil_min = seuil_min;
        }        

        public int RecupererId()
        {
            return id;
        }

        public string RecupererNom()
        {
            return nom;
        }
        public int RecupererQuantiteStock()
        {
            return stock;
        }
        public string RecupererUnite()
        {
            return unite;
        }        
        public int RecupererSeuilMinimal()
        {
            return seuil_min;
        }


        public bool EstSousSeuil()
        {
            return stock < seuil_min;
        }

        public void AjouterStock(int quantite)
        {
            stock += quantite;
        }

        public void RetirerStock(int quantite)
        {
            if (quantite <= stock)
            {
                stock -= quantite;
            }
            else
            {
                throw new InvalidOperationException("Quantité à retirer supérieure au stock disponible.");
            }
        }
    }
}
