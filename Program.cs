using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProgTetelek
{
    public class Program
    {
        static void Main(string[] args)
        {
            int[] szamok = { 5, 2, 9, 1, 7, 3, 8 };
            string[] nevek = { "Anna", "Bela", "Cecil", "Dani" };

            Console.WriteLine($"Összegzés: {Osszegzes(szamok)}");
            Console.WriteLine($"Megszámlálás páros: {MegszamlalasParos(szamok)}");
            Console.WriteLine($"Maximum: {Maximum(szamok)}");
            Console.WriteLine($"Minimum: {Minimum(szamok)}");
            Console.WriteLine($"Eldöntés van-e 7: {Eldontes(szamok, 7)}");
            Console.WriteLine($"Kiválasztás 7 indexe: {Kivalasztas(szamok, 7)}");
            Console.WriteLine($"Lineáris keresés 9 indexe: {LinearisKereses(szamok, 9)}");

            int[] masolat = Masolas(szamok);
            Kiir("Másolás", masolat);

            int[] parosak = KivalogatasParos(szamok);
            Kiir("Kiválogatás páros", parosak);

            int[] novekvo = Masolas(szamok);
            BuborekRendezes(novekvo);
            Kiir("Buborék rendezés", novekvo);

            int[] csokkeno = Masolas(szamok);
            BuborekRendezesCsokkeno(csokkeno);
            Kiir("Buborék rendezés csökkenő", csokkeno);

            int[] rendezett = { 1, 2, 3, 5, 7, 8, 9 };
            Console.WriteLine($"Bináris keresés 7 indexe: {BinarisKereses(rendezett, 7)}");
        }

        static int Osszegzes(int[] tomb)
        {
            int osszeg = 0;

            for (int i = 0; i < tomb.Length; i++)
            {
                osszeg += tomb[i];
            }

            return osszeg;
        }

        static int MegszamlalasParos(int[] tomb)
        {
            int db = 0;

            for (int i = 0; i < tomb.Length; i++)
            {
                if (tomb[i] % 2 == 0)
                {
                    db++;
                }
            }

            return db;
        }

        static int Maximum(int[] tomb)
        {
            int max = tomb[0];

            for (int i = 1; i < tomb.Length; i++)
            {
                if (tomb[i] > max)
                {
                    max = tomb[i];
                }
            }

            return max;
        }

        static int Minimum(int[] tomb)
        {
            int min = tomb[0];

            for (int i = 1; i < tomb.Length; i++)
            {
                if (tomb[i] < min)
                {
                    min = tomb[i];
                }
            }

            return min;
        }

        static bool Eldontes(int[] tomb, int keresett)
        {
            int i = 0;

            while (i < tomb.Length && tomb[i] != keresett)
            {
                i++;
            }

            return i < tomb.Length;
        }

        static int Kivalasztas(int[] tomb, int keresett)
        {
            int i = 0;

            while (tomb[i] != keresett)
            {
                i++;
            }

            return i;
        }

        static int LinearisKereses(int[] tomb, int keresett)
        {
            int i = 0;

            while (i < tomb.Length && tomb[i] != keresett)
            {
                i++;
            }

            if (i < tomb.Length)
            {
                return i;
            }

            return -1;
        }

        static int[] Masolas(int[] tomb)
        {
            int[] uj = new int[tomb.Length];

            for (int i = 0; i < tomb.Length; i++)
            {
                uj[i] = tomb[i];
            }

            return uj;
        }

        static int[] KivalogatasParos(int[] tomb)
        {
            int db = 0;

            for (int i = 0; i < tomb.Length; i++)
            {
                if (tomb[i] % 2 == 0)
                {
                    db++;
                }
            }

            int[] eredmeny = new int[db];
            int index = 0;

            for (int i = 0; i < tomb.Length; i++)
            {
                if (tomb[i] % 2 == 0)
                {
                    eredmeny[index] = tomb[i];
                    index++;
                }
            }

            return eredmeny;
        }

        static void BuborekRendezes(int[] tomb)
        {
            for (int i = 0; i < tomb.Length - 1; i++)
            {
                for (int j = 0; j < tomb.Length - 1 - i; j++)
                {
                    if (tomb[j] > tomb[j + 1])
                    {
                        int seged = tomb[j];
                        tomb[j] = tomb[j + 1];
                        tomb[j + 1] = seged;
                    }
                }
            }
        }

        static void BuborekRendezesCsokkeno(int[] tomb)
        {
            for (int i = 0; i < tomb.Length - 1; i++)
            {
                for (int j = 0; j < tomb.Length - 1 - i; j++)
                {
                    if (tomb[j] < tomb[j + 1])
                    {
                        int seged = tomb[j];
                        tomb[j] = tomb[j + 1];
                        tomb[j + 1] = seged;
                    }
                }
            }
        }

        static int BinarisKereses(int[] tomb, int keresett)
        {
            int eleje = 0;
            int vege = tomb.Length - 1;

            while (eleje <= vege)
            {
                int kozep = (eleje + vege) / 2;

                if (tomb[kozep] == keresett)
                {
                    return kozep;
                }
                else if (tomb[kozep] < keresett)
                {
                    eleje = kozep + 1;
                }
                else
                {
                    vege = kozep - 1;
                }
            }

            return -1;
        }

        static void Kiir(string cim, int[] tomb)
        {
            Console.Write($"{cim}: ");

            for (int i = 0; i < tomb.Length; i++)
            {
                Console.Write(tomb[i] + " ");
            }

            Console.WriteLine();
        }
    }

}
