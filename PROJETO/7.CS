using System;

namespace PROJETO
{
    internal class Ex7
    {
        static void Main(string[] args)
        {
            Console.Write("Base: ");
            int b = int.Parse(Console.ReadLine());

            Console.Write("Expoente: ");
            int e = int.Parse(Console.ReadLine());

            int resultado = 1;

            for (int i = 1; i <= e; i++)
            {
                resultado *= b;
            }

            Console.WriteLine("Resultado = " + resultado);

            Console.ReadLine();
        }
    }
}