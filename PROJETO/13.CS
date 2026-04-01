using System;

namespace PROJETO
{
    internal class Ex13
    {
        static void Main(string[] args)
        {
            int[] numeros = { 1, 2, 3, 4, 5 };
            int soma = 0;

            foreach (int n in numeros)
            {
                soma += n;
            }

            Console.WriteLine("Soma = " + soma);

            Console.ReadLine();
        }
    }
}