using System;
using System.Collections.Generic;
using System.Text;

namespace jareltoo2
{
    internal class StartPage
    {
        public static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            while (true)
            {
                try
                {
                    Console.WriteLine("""
                    Tere! Vali tegevus: 
                    1. Taksokalkulaator
                    2. Kellaaja eraldaja
                    3. Taringuviske statistika
                    4. Ringi andmed!
                    """);
                    string valik = Console.ReadLine();
                    switch (valik)
                    {
                        case "1": Alamfunktsioonid.TaksoKalkulaator(); break;
                        case "2": Alamfunktsioonid.HindaKelleaega(); break;
                        case "3": Alamfunktsioonid.TaringuStatistika(); break;
                        case "4":
                            {
                                Console.WriteLine("Sisesta raadius: ");
                                double raadius = double.Parse(Console.ReadLine());
                                var tulemus = Alamfunktsioonid.ArvutaRing(raadius);
                                Console.WriteLine($"Umbermoot = {tulemus.Item1} cm, Pindala = {tulemus.Item2} cm");
                                break;
                            }
                    }       
                }
                catch (Exception e)
                {
                    Console.WriteLine($"Viga!: {e}");
                }
                
            } 
        }
    }
}
