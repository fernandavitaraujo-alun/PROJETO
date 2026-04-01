using System;

namespace PROJETO
{
    internal class Ex5
    {
        static void Main(string[] args)
        {
            Console.Write("6: ");
            int num = int.Parse(Console.ReadLine());

            int fatorial = 1;

            for (int i = 1; i <= num; i++)
            {
                fatorial *= i;
            }

            Console.WriteLine("Fatorial = " + fatorial);

            Console.ReadLine();
        }
    }
}