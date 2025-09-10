using System;
namespace Operators
{
    class Program
    {
        static void Main(string[] args)
        {
            int a = 10;
            int b = 3;
            Console.WriteLine(a / b);

            int c = 4;
            Console.WriteLine(a + b * c);

            Console.WriteLine(a > b);
            Console.WriteLine(!(a > b));
            Console.WriteLine(!(a != b));
            Console.WriteLine(a > b && a > c);
        }
    }
}