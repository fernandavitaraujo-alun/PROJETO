using System;

namespace PROJETO
{
    internal class Ex12
    {
        static void Main(string[] args)
        {
            string[] nomes = { "Ana", "Carlos", "João", "Maria", "Pedro" };

            foreach (string nome in nomes)
            {
                Console.WriteLine($"Bem-vindo, {nome}");
            }

            Console.ReadLine();
        }
    }
}