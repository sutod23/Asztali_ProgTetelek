using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SutoD_Linq
{
    public class Program
    {
        static void Main(string[] args)
        {
            List<int> szamok = new List<int>() { 5, 2, 9, 1, 7, 3, 8, 2 };

            List<Termek> termekek = new List<Termek>()
            {
                new Termek(1, "Alma", "Gyumolcs", 250),
                new Termek(2, "Korte", "Gyumolcs", 300),
                new Termek(3, "Kenyer", "Pekaru", 700),
                new Termek(4, "Tej", "Tejtermek", 450),
                new Termek(5, "Sajt", "Tejtermek", 1200)
            };

            Console.WriteLine(szamok.Count());
            Console.WriteLine(szamok.Sum());
            Console.WriteLine(szamok.Average());
            Console.WriteLine(szamok.Min());
            Console.WriteLine(szamok.Max());

            Console.WriteLine(szamok.Count(x => x % 2 == 0));
            Console.WriteLine(szamok.Any(x => x == 7));
            Console.WriteLine(szamok.All(x => x > 0));

            int elso = szamok.First();
            int elsoNagyobb = szamok.First(x => x > 5);
            int vagyNulla = szamok.FirstOrDefault(x => x > 100);

            List<int> parosak = szamok.Where(x => x % 2 == 0).ToList();
            List<int> rendezett = szamok.OrderBy(x => x).ToList();
            List<int> csokkeno = szamok.OrderByDescending(x => x).ToList();

            List<int> egyediek = szamok.Distinct().ToList();

            int legkisebb = szamok.Min();
            int legnagyobb = szamok.Max();

            Termek legdragabb = termekek.MaxBy(x => x.Ar);
            Termek legolcsobb = termekek.MinBy(x => x.Ar);

            List<Termek> gyumolcsok = termekek
                .Where(x => x.Kategoria == "Gyumolcs")
                .ToList();

            List<Termek> dragak = termekek
                .Where(x => x.Ar > 500)
                .ToList();

            List<Termek> nevSzerint = termekek
                .OrderBy(x => x.Nev)
                .ToList();

            List<Termek> arSzerintCsokkeno = termekek
                .OrderByDescending(x => x.Ar)
                .ToList();

            bool vanSajt = termekek.Any(x => x.Nev == "Sajt");

            Termek keresett = termekek.FirstOrDefault(x => x.Kod == 3);

            if (keresett != null)
            {
                Console.WriteLine(keresett.Nev);
            }

            List<string> nevek = termekek
                .Select(x => x.Nev)
                .ToList();

            List<string> kategoriak = termekek
                .Select(x => x.Kategoria)
                .Distinct()
                .ToList();

            foreach (string kategoria in kategoriak)
            {
                int db = termekek.Count(x => x.Kategoria == kategoria);
                Console.WriteLine($"{kategoria}: {db} db");
            }
        }
    }

    public class Termek
    {
        public int Kod { get; set; }
        public string Nev { get; set; }
        public string Kategoria { get; set; }
        public int Ar { get; set; }

        public Termek(int kod, string nev, string kategoria, int ar)
        {
            Kod = kod;
            Nev = nev;
            Kategoria = kategoria;
            Ar = ar;
        }
    }
}
