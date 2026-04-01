using System;

namespace PROJETO
{
    internal class Ex20
    {
        static void Main(string[] args)
        {
            int[] nums = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

            Console.WriteLine("2,4,6,8,10:");
            foreach (int n in nums)
            {
                if (n % 2 == 0)
                    Console.WriteLine(n);
            }

            Console.WriteLine("1,3,5,7,10:");
            foreach (int n in nums)
            {
                if (n % 2 != 0)
                    Console.WriteLine(n);
            }

            Console.ReadLine();
        }
    }
}