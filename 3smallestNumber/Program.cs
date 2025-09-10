using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        while (true)
        {
            Console.Write("Enter at least 5 comma-separated numbers (e.g. 5, 1, 9, 2, 10): ");
            string input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Invalid List. Try again.");
                continue;
            }

            // Split the input and parse numbers
            string[] parts = input.Split(',');
            if (parts.Length < 5)
            {
                Console.WriteLine("Invalid List. Try again.");
                continue;
            }

            List<int> numbers = new List<int>();
            bool allValid = true;

            foreach (var part in parts)
            {
                int number;
                if (int.TryParse(part.Trim(), out number))
                {
                    numbers.Add(number);
                }
                else
                {
                    Console.WriteLine("Invalid number format. Try again.");
                    allValid = false;
                    break;
                }
            }

            if (!allValid)
                continue;

            // Sort the list and take first 3 elements
            numbers.Sort();
            Console.WriteLine("The 3 smallest numbers are:");
            for (int i = 0; i < 3; i++)
            {
                Console.Write(numbers[i] + " ");
            }
            Console.WriteLine();
            break;
        }
    }
}
