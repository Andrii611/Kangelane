using System;
using System.Collections.Generic;
using System.Text;

namespace Kangelane
{
    class Kangelane
    {
        private string nimi;
        private string asukoht;

        public Kangelane(string nimi, string asukoht)
        {
            this.nimi = nimi;
            this.asukoht = asukoht;
        }

        public string Nimi
        {
            get { return nimi; }
            set { nimi = value; }
        }

        public string Asukoht
        {
            get { return asukoht; }
            set { asukoht = value; }
        }

        public virtual int Paasta(int ohus)
        {
            return (int)Math.Round(ohus * 0.95);
        }

        public virtual string Vormiriietus()
        {
            return nimi + " kannab tumedat ulikonda ja maski.";
        }

        public virtual string Tervitus()
        {
            return "Tere! Mina olen " + nimi + " ja kaitsen " + asukoht + " linna.";
        }

        public virtual string MissiooniStaatus()
        {
            return nimi + " on saadaval " + asukoht + " linnas.";
        }

        public override string ToString()
        {
            return "Kangelane: " + nimi + " | " + asukoht;
        }
    }
}
