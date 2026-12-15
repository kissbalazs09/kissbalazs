using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1.feladat
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] szamok = new int[10];
            Random rnd = new Random();
            for (int i = 0; i < szamok.Length; i++)
            {
                szamok[i] = rnd.Next(1,101);
            }
            Console.WriteLine($"A tömb elemei: {string.Join(" ", szamok)}");

            int parosDb = 0;
            int paratlanDb = 0;
            foreach (var szam in szamok)
            {
                if (szam % 2 == 0)
                {
                    parosDb++;
                }
                else
                {
                    paratlanDb++;
                }
            }

            Console.WriteLine();
            Console.WriteLine();


            Console.WriteLine($"Páros számok száma: {parosDb}");
            Console.WriteLine($"Páratlan számok száma: {paratlanDb}");


            Console.ReadKey();
        }
    }
}
