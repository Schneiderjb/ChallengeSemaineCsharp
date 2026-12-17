using System;
using System.Collections.Generic;
using System.Text;

namespace ChallengeSemaineC_
{
    public class Parent
    {
        private int id;
        private string nom;
        private string prenom;
        private string email;
        private string mot_de_passe;
        private string telephone;
        private string adresse_livraison;
        private string complement_adresse;
        private string code_postal;
        private string ville;
        private string pays;
        private string token_reset;
        private DateTime token_expiration;

        public Parent(int id, string nom, string prenom, string email, string mot_de_passe, string telephone, string adresse_livraison, string complement_adresse, string code_postal, string ville, string pays, string token_reset, DateTime token_expiration)
        {
            this.id = id;
            this.nom = nom;
            this.prenom = prenom;
            this.email = email;
            this.mot_de_passe = mot_de_passe;
            this.telephone = telephone;
            this.adresse_livraison = adresse_livraison;
            this.complement_adresse = complement_adresse;
            this.code_postal = code_postal;
            this.ville = ville;
            this.pays = pays;
            this.token_reset = token_reset;
            this.token_expiration = token_expiration;
        }

        public int RecupererId()
        {
            return id;
        }

        public string RecupererNom()
        {
            return nom;
        }

        public string RecupererPrenom()
        {
            return prenom;
        }

        public string RecupererEmail()
        {
            return email;
        }

        public string RecupererMotDePasse()
        {
            return mot_de_passe;
        }

        public string RecupererTelephone()
        {
            return telephone;
        }

        public string RecupererAdresseLivraison()
        {
            return adresse_livraison;
        }

        public string RecupererComplementAdresse()
        {
            return complement_adresse;
        }

        public string RecupererCodePostal()
        {
            return code_postal;
        }

        public string RecupererVille()
        {
            return ville;
        }

        public string RecupererPays()
        {
            return pays;
        }

        public string RecupererTokenReset()
        {
            return token_reset;
        }

        public DateTime RecupererTokenExpiration()
        {
            return token_expiration;
        }
    }
}
