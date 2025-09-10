using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<int> numbers = new List<int>();

        Console.WriteLine("Enter 5 unique numbers:");

        while (numbers.Count < 5)
        {
            Console.Write($"Enter number {numbers.Count + 1}: ");
            int number = Convert.ToInt32(Console.ReadLine());

            if (numbers.Contains(number))
            {
                Console.WriteLine("Number already entered. Please enter a different number.");
                continue;
            }

            numbers.Add(number);
        }



        numbers.Sort();

        Console.WriteLine("Sorted unique numbers:");
        foreach (int num in numbers)
        {
            Console.Write(num + " ");
        }

        Console.WriteLine();
    }
}
