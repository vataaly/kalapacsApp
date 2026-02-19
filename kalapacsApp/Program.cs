using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Diagnostics;

namespace kalapacsApp
{


    internal class Program
    {
        public static List<Sportolo> sportolok = new List<Sportolo>();




        static void Main(string[] args)
        {
            adatbeaolvas();
            negyes();
            otos();
            hatos();
            hetes();
            nyolcas();

        }

        public static void adatbeaolvas()
        {
            string _forras = "kalapacsvetes.txt";
            using (StreamReader sr = new StreamReader(_forras))
            {
                sr.ReadLine();
                while (!sr.EndOfStream)
                {
                    string[] adatok = sr.ReadLine().Split(';');
                    int helyezes;
                    if (!int.TryParse(adatok[0], out helyezes))
                    {
                        helyezes = 0;
                    }
                    double eredmeny;
                    if (!double.TryParse(adatok[1], out eredmeny))
                    {
                        eredmeny = 0;
                    }
                    string sportoloNev = adatok[2];
                    string orszagKod = adatok[3];
                    string helyszin = adatok[4];
                    DateTime datum;
                    if (!DateTime.TryParse(adatok[5], out datum))
                    {
                        datum = DateTime.MinValue;
                    }
                    sportolok.Add(new Sportolo(helyezes, eredmeny, sportoloNev, orszagKod, helyszin, datum));

                }
                
            }
        }

        public static void negyes()
        {
            
            int eredmenyCount = sportolok.Count;
            Console.WriteLine($"4. feladat: {eredmenyCount} dobas eredménye található");

        }

        public static void otos()
        {
            int magyarDobasok = sportolok.Count(s => s.orszagKod == "HUN");
            double atlag = sportolok.Where(s => s.orszagKod =="HUN").Average(s => s.eredmeny);
            Console.WriteLine($"5. feladat: A magyar sportolók átlagosan {atlag:F2} métert dobnak.");
        }

        public static void hatos()
        {
            Console.Write("6. feladat: Kérem az évszámot: ");
            int evszam;
            if(!int.TryParse(Console.ReadLine(), out evszam))
            {
                Console.WriteLine("Érvénytelen évszám!");
                
            }
            else
            {
                var evszamDobasok = sportolok.Where(s => s.datum.Year == evszam).ToList();
                if (evszamDobasok.Count == 0)
                {
                    Console.WriteLine($"Nincs dobás az évben: {evszam}");
                }
                else
                {
                    Console.WriteLine($"Dobások az évben {evszam}:");
                    foreach (var dobas in evszamDobasok)
                    {
                        Console.WriteLine($"{dobas.sportoloNev}");
                    }
                }
            }
        }

        public static void hetes()
        {
            Console.WriteLine("7. feladat: Statisztika");
            var stat = new Dictionary<string, int>();
            foreach (var s in sportolok)
            {
                if (stat.ContainsKey(s.orszagKod))
                    stat[s.orszagKod]++;
                else
                    stat[s.orszagKod] = 1;
            }
            foreach (var kvp in stat)
            {
                Console.WriteLine($"\t{kvp.Key} - {kvp.Value} db");
            }
        }

        public static void nyolcas()
        {
            string outputFile = "magyarok.txt";
            var magyarSportolok = sportolok.Where(s => s.orszagKod == "HUN");
            using (var sw = new StreamWriter(outputFile, false, Encoding.UTF8))
            {
                foreach (var s in magyarSportolok)
                {
                    sw.WriteLine($"{s.helyezes};{s.eredmeny};{s.sportoloNev};{s.orszagKod};{s.helyszin};{s.datum:yyyy.MM.dd}");
                }
            }
            Console.WriteLine("8. feladat: magyarok.txt fájl létrehozva.");
        }
    }
}
