using System;
using System.Collections.Generic;
using System.Text;

namespace ChallengeSemaineC_
{
    public class Utilisateur
    {
        private int id;
        private string login;
        private string mdp;
        private Role role;
        private Atelier atelier;

        public Utilisateur(int id, string login, string mdp, Role role, Atelier atelier)
        {
            this.id = id;
            this.login = login;
            this.mdp = mdp;
            this.role = role;
            this.atelier = atelier;
        }

        public int RecupererId()
        {
            return id;
        }

        public string RecupererLogin()
        {
            return login;
        }

        public string RecupererMdp()
        {
            return mdp;
        }

        public Role RecupererRole()
        {
            return role;
        }

        public Atelier RecupererAtelier()
        {
            return atelier;
        }
    }
}
