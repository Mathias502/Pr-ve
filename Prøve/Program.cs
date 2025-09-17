using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace Prøve
{
    internal class Program
    {
        static void Main(string[] args) //Del 1 Oppgave 1
        {
            Console.WriteLine("skriv inn et tall");
            int tall = Convert.ToInt32(Console.ReadLine());
            if (tall >= 10)
            {
                Console.WriteLine("Tallet er stort");
            }
            else
            {
                Console.WriteLine("Tallet er lite");
            }

            //Del 1 Oppgave 2
            for (int i = 1; i <= 5; i++)
            {
                Console.WriteLine(i);
            }

            //Del 1 Oppgave 3

            Console.WriteLine("Hei,verden!");

            //Del 1 Oppgave 4
            string[] navn = { "Mathias", "Abdi", "Eirik" };


            for (int i = 0; i < navn.Length; i++)
            {
                Console.WriteLine(navn[i]);


            }
            //Del 2 Oppgave 5
            Console.WriteLine("Skriv inn et tall");
            int Tall = int.Parse(Console.ReadLine());

            if (Tall > 0)
            {
                Console.WriteLine("Tallet er positivt");
            }
            else if (Tall < 0)
            {
                Console.WriteLine("Tallet er negativt");
            }
            else
            {
                Console.WriteLine("Tallet er null");
            }
            





        }
    }
}
