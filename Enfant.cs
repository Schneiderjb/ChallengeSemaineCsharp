using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms.Design;

namespace ChallengeSemaineC_
{
    public class Enfant
    {
        private int id;
        private string prenom;
        private string nom;
        private DateTime date_naissance;
        private bool est_sage = true;
        private Parent parent;

        public Enfant(int id, string prenom, string nom, DateTime date_naissance, bool est_sage, Parent parent)
        {
            this.id = id;
            this.prenom = prenom;
            this.nom = nom;
            this.date_naissance = date_naissance;
            this.est_sage = est_sage;
            this.parent = parent;
        }

        public int RecupererId()
        {
            return id;
        }
        public string RecupererPrenom()
        {
            return prenom;
        }
        public string RecupererNom()
        {
            return nom;
        }
        public DateTime RecupererDateNaissance()
        {
            return date_naissance;
        }
        public bool RecupererEstSage()
        {
            return est_sage;
        }
        public Parent RecupererParent()
        {
            return parent;
        }
    }
}
