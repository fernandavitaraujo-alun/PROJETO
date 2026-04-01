using System;

namespace PROJETO
{
    internal class Ex4
    {
        static void Main(string[] args)
        {
            Console.Write("Início: ");
            int inicio = int.Parse(Console.ReadLine());

            Console.Write("Fim: ");
            int fim = int.Parse(Console.ReadLine());

            int soma = 0;

            for (int i = inicio; i <= fim; i++)
            {
                soma += i;
            }

            Console.WriteLine("Soma = " + soma);

            Console.ReadLine();
        }
    }
}