using System;

namespace PROJETO
{
    internal class Ex8
    {
        static void Main(string[] args)
        {
            Console.Write("8: ");
            int x = int.Parse(Console.ReadLine());

            for (int i = 1; i <= x; i++)
            {
                Console.WriteLine(new string('*', i));
            }

            Console.ReadLine();
        }
    }
}