using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Text;

namespace ChallengeSemaineC_
{
    public class Lettre
    {
        private int id;
        private year annee;
        private string message;
        private DateTime date_envoi;
        private Enfant enfant;

        public Lettre(int id, year annee, string message, DateTime date_envoi, Enfant enfant)
        {
            this.id = id;
            this.annee = annee;
            this.message = message;
            this.date_envoi = date_envoi;
            this.enfant = enfant;
        }

        public int RecupererId()
        {
            return id;
        }

        public year RecupererAnnee()
        {
            return annee;
        }

        public string RecupererMessage()
        {
            return message;
        }

        public DateTime RecupererDateEnvoi()
        {
            return date_envoi;
        }

        public Enfant RecupererEnfant()
        {
            return enfant;
        }
    }
}
