using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace jareltoo2
{
    internal class Alamfunktsioonid
    {
        public static void TaksoKalkulaator()
        {
            try
            {
                Console.WriteLine("Sisesta sisseistumistasu € (nt. 12.99): ");
                double sisseistumistasu = double.Parse(Console.ReadLine());
                Console.WriteLine("Sisesta kilomeetri hind €: ");
                double kmhind = double.Parse(Console.ReadLine());
                Console.WriteLine("Sisesta labitud kilomeetrid: ");
                double labiKmtrid = double.Parse(Console.ReadLine());

                double tulemus = sisseistumistasu + (kmhind * labiKmtrid);
                Console.WriteLine($"Takso hind on: {tulemus} €");
            }
            catch (Exception e) 
            {
                Console.WriteLine($"Viga!: {e}");
            }
        }

        public static void HindaKelleaega()
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("Sisesta kellaeg (HH:MM:SS) nt. 12:30:51 : ");
                    string datasunni = Console.ReadLine();
                    int count = datasunni.Length;
                    if (count == 8 && datasunni[2] == ':' && datasunni[5] == ':')
                    {
                        string vastus1 = datasunni.Substring(0, 2);
                        string vastus2 = datasunni.Substring(3, 2);
                        string vastus3 = datasunni.Substring(6, 2);
                        if (int.Parse(vastus1) > 60 || int.Parse(vastus2) > 60 || int.Parse(vastus3) > 60)
                        {
                            Console.WriteLine("Kellarv võib olla ainult 60.");
                            continue;
                        }
                        Console.WriteLine($"Praegu on: {vastus1} tundid, {vastus2} minutit ja {vastus3} sekundid");
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Palun sisesta 8 pikkus arv ':'ga (nt. 12:30:51) ");
                    }
                }
                catch (Exception m)
                {

                    Console.WriteLine(m);
                }

            }
        }

        public static void TaringuStatistika()
        {
            List<int> taringud = new List<int>();
            int bingo = 0;
            Random rnd = new Random();
            for (int i = 0; i < 9; i++)
            {
                int result = rnd.Next(0, 7);
                taringud.Add(result);
                if (result == 6)
                {
                    bingo++;
                }
            }
            Console.WriteLine("----- Tulemused -----");
            Console.WriteLine("- Kõik arvud -");
            foreach (int i in taringud)
            {
                Console.WriteLine(i);
            }

            Console.WriteLine("- Mitu korda visati maksimumpunkte ehk numbrit 6?\r\n\r\n -");
            Console.WriteLine($"{bingo} korda.");
        }

        public static Tuple<double, double> ArvutaRing(double raadius)
        {
            double pindala = Math.PI * raadius * raadius;
            double umbermoot = 2 * Math.PI * raadius;
            return Tuple.Create(umbermoot, pindala);
        }
    }
}
