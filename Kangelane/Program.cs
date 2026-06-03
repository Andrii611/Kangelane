using System;
using System.Collections.Generic;
using System.IO;

namespace Kangelane
{
    class Program
    {
        static List<Kangelane> kangelased = new List<Kangelane>();

        static void LoeKangelasedFailist(string failinimi)
        {
            if (!File.Exists(failinimi))
            {
                Console.WriteLine("Faili ei leitud: " + failinimi);
                return;
            }

            foreach (string rida in File.ReadAllLines(failinimi))
            {
                if (string.IsNullOrWhiteSpace(rida)) continue;

                string[] osad = rida.Split('/');
                if (osad.Length < 2) continue;

                string nimiOsa = osad[0].Trim();
                string linn = osad[1].Trim();
                bool onSuper = nimiOsa.EndsWith("*");
                string puhasNimi = nimiOsa.TrimEnd('*').Trim();

                if (onSuper)
                    kangelased.Add(new SuperKangelane(puhasNimi, linn));
                else
                    kangelased.Add(new Kangelane(puhasNimi, linn));
            }
        }

        static void Main()
        {
            LoeKangelasedFailist("andmed.txt");

            foreach (Kangelane k in kangelased)
            {
                Console.WriteLine(k.ToString());
                Console.WriteLine("Tervitus: " + k.Tervitus());
                Console.WriteLine("Vormiriietus: " + k.Vormiriietus());
                Console.WriteLine("Missioon: " + k.MissiooniStaatus());
                Console.WriteLine("Paastatud: " + k.Paasta(1000) + " / 1000");
                Console.WriteLine();
            }

            int kokku = 0;
            foreach (Kangelane k in kangelased)
                kokku += k.Paasta(1000);

            Console.WriteLine("Kogu paastatuid: " + kokku);
        }
    }
}
