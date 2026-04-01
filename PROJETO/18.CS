using System;

namespace PROJETO
{
    internal class Ex18
    {
        static void Main(string[] args)
        {
            double[] precos = { 10.0, 20.0, 30.0 };

            foreach (double p in precos)
            {
                double novo = p * 1.10;
                Console.WriteLine(novo);
            }

            Console.ReadLine();
        }
    }
}