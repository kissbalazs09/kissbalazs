using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2.feladat
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] homersekletek = { 12, 8, -1, 5, 14, 7, 2 };
            Console.WriteLine($"A heti hőmérsékletek: {string.Join(" ", homersekletek)}");

            Console.WriteLine($"A legalacsonyabb hőmérséklet: {homersekletek.Min()}");
            Console.WriteLine($"A legmagasabb hőmérséklet: {homersekletek.Max()}");
            Console.WriteLine($"A heti átlaghőmérséklet: {homersekletek.Average()}");






            Console.ReadKey();
        }
    }
}
