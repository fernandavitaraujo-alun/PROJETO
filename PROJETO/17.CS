
using System;

namespace PROJETO
{
    internal class Ex17
    {
        static void Main(string[] args)
        {
            Console.Write("numeros: ");
            string palavra = Console.ReadLine();

            for (int i = palavra.Length - 1; i >= 0; i--)
            {
                Console.Write(palavra[i]);
            }

            Console.ReadLine();
        }
    }
}