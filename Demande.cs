using System;
using System.Collections.Generic;
using System.Text;

namespace ChallengeSemaineC_
{
    public class Demande
    {
        private int id;
        private int rang;
        private DateTime date_maj;
        private Lettre lettre;
        private Jouet jouet;
        private Etat etat;
        private Utilisateur utilisateur;

        public Demande(int id, int rang, DateTime date_maj, Lettre lettre, Jouet jouet, Etat etat, Utilisateur utilisateur)
        {
            this.id = id;
            this.rang = rang;
            this.date_maj = date_maj;
            this.lettre = lettre;
            this.jouet = jouet;
            this.etat = etat;
            this.utilisateur = utilisateur;
        }

        public int RecupererId()
        {
            return id;
        }
        public int RecupererRang()
        {
            return rang;
        }
        public DateTime RecupererDateMaj()
        {
            return date_maj;
        }
        public Lettre RecupererLettre()
        {
            return lettre;
        }
        public Jouet RecupererJouet()
        {
            return jouet;
        }
        public Etat RecupererEtat()
        {
            return etat;
        }
        public Utilisateur RecupererUtilisateur()
        {
            return utilisateur;
        }
    }
}
