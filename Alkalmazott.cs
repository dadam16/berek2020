using System;
using System.Collections.Generic;
using System.Text;

namespace bérek2020
{
    internal class Alkalmazott
    {
        private string nev;
        private string neme;
        private string reszleg;
        private int belepesiEv;
        private int ber;

        public Alkalmazott(string nev, string neme, string reszleg, int belepesiEv, int ber)
        {
            this.nev = nev;
            this.neme = neme;
            this.reszleg = reszleg;
            this.belepesiEv = belepesiEv;
            this.ber = ber;
        }

        public string Nev { get => nev; set => nev = value; }
        public string Neme { get => neme; set => neme = value; }
        public string Reszleg { get => reszleg; set => reszleg = value; }
        public int BelepesiEv { get => belepesiEv; set => belepesiEv = value; }
        public int Ber { get => ber; set => ber = value; }

        public override string ToString()
        {
            return $"{nev} {neme} {reszleg} {belepesiEv} {ber}";
		}
    }
}
