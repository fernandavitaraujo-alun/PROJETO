using System;

namespace PROJETO
{
    internal class Ex9
    {
        static void Main(string[] args)
        {
            Console.Write("3: ");
            int num = int.Parse(Console.ReadLine());

            bool primo = true;

            if (num < 2) primo = false;

            for (int i = 2; i < num; i++)
            {
                if (num % i == 0)
                {
                    primo = false;
                    break;
                }
            }

            Console.WriteLine(primo ? "É primo" : "Não é primo");

            Console.ReadLine();
        }
    }
}