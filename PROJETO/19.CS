using System;

namespace PROJETO
{
    internal class Ex19
    {
        static void Main(string[] args)
        {
            string[] frutas = { "maçã", "banana", "uva", "laranja" };

            Console.Write("banana: ");
            string busca = Console.ReadLine();

            bool encontrada = false;

            foreach (string f in frutas)
            {
                if (f.ToLower() == busca.ToLower())
                {
                    encontrada = true;
                    break;
                }
            }

            Console.WriteLine(encontrada ? "Encontrada!" : "Não encontrada.");

            Console.ReadLine();
        }
    }
}