using System;

namespace PROJETO
{
    internal class Ex10
    {
        static void Main(string[] args)
        {
            int a = 0, b = 1;

            for (int i = 0; i < 15; i++)
            {
                Console.WriteLine(a);
                int temp = a + b;
                a = b;
                b = temp;
            }

            Console.ReadLine();
        }
    }
}
    }
}
