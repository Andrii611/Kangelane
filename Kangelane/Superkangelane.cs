using System;
using System.Collections.Generic;
using System.Text;

namespace Kangelane
{
    class SuperKangelane : Kangelane
    {
        private double osavus;

        public SuperKangelane(string nimi, string asukoht) : base(nimi, asukoht)
        {
            Random rnd = new Random();
            osavus = 1.0 + rnd.NextDouble() * 4.0;
        }

        public double Osavus
        {
            get { return osavus; }
        }

        public override int Paasta(int ohus)
        {
            return (int)Math.Round(ohus * ((95.0 + osavus) / 100.0));
        }

        public override string Vormiriietus()
        {
            return Nimi + " kannab superkangelase kostüümi.";
        }

        public override string Tervitus()
        {
            return "Mina olen " + Nimi + " – " + Asukoht + " kaitsja!";
        }

        public override string MissiooniStaatus()
        {
            Random rnd = new Random();
            if (rnd.Next(2) == 0)
                return Nimi + " on praegu missioonil.";
            else
                return Nimi + " on puhkehetkel.";
        }

        public override string ToString()
        {
            return "SuperKangelane: " + Nimi + " | " + Asukoht + " | Osavus: " + osavus.ToString("F2");
        }
    }
}
