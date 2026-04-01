using System;

namespace PROJETO
{
    internal class _01
    {
        static void Main(string[] args)
        {
            Console.Write("5: ");

            int num = int.Parse(Console.ReadLine());

            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine($"{num} x {i} = {num * i}");
            }

            Console.ReadLine(); 
        }
    }
}