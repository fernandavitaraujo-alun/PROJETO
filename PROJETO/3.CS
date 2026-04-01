using System;

namespace PROJETO
{
    internal class Ex3
    {
        static void Main(string[] args)
        {
            Console.Write("5: ");
            int n = int.Parse(Console.ReadLine());

            for (int i = n; i >= 0; i--)
            {
                Console.WriteLine(i);
            }

            Console.ReadLine();
        }
    }
}