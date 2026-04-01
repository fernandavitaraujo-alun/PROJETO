using System;

namespace PROJETO
{
    internal class Ex16
    {
        static void Main(string[] args)
        {
            int[] nums = { -3, 5, -1, 8, 0, 2 };

            foreach (int n in nums)
            {
                if (n > 0)
                    Console.WriteLine(n);
            }

            Console.ReadLine();
        }
    }
}