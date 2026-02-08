using System;
using Oracle.ManagedDataAccess.Client; 

namespace WepASPProject
{
    public class User
    {
        public int id { get; private set; }
        public string nume { get; set; }
        public string prenume { get; set; }
        public string functie { get; set; }
        public int salar_baza { get; set; }
        public int spor { get; set; }
        public int premii_brute { get; set; }
        public int retineri { get; set; }

        public int total_brut { get; private set; }
        public int brut_impozitabil { get; private set; }
        public int impozit { get; private set; }
        public int cas { get; private set; }
        public int cass { get; private set; }
        public int virat_card { get; private set; }

        public User(int id, string nume, string prenume, string functie, int salar_baza, int spor, int premii_brute, int retineri)
        {
            this.id = id;
            this.nume = nume;
            this.prenume = prenume;
            this.functie = functie;
            this.salar_baza = salar_baza;
            this.spor = spor;
            this.premii_brute = premii_brute;
            this.retineri = retineri;
        }

    }
}