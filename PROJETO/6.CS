using System;

namespace PROJETO
{
    internal class Ex6
    {
        static void Main(string[] args)
        {
            Console.Write("10: ");
            int qtd = int.Parse(Console.ReadLine());

            double soma = 0;

            for (int i = 1; i <= qtd; i++)
            {
                Console.Write($"Nota {i}: ");
                soma += double.Parse(Console.ReadLine());
            }

            Console.WriteLine("Média = " + (soma / qtd));

            Console.ReadLine();
        }
    }
}