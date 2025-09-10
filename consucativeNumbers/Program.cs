using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.Write("Enter numbers separated by hyphens (5-6-7-8-9): ");
        string input = Console.ReadLine();

       
        string[] parts = input.Split('-');
        List<int> numbers = new List<int>();

        foreach (var part in parts)
        {
            int number;
            if (int.TryParse(part.Trim(), out number))
            {
                numbers.Add(number);
            }
            else
            {
                Console.WriteLine("Invalid input.");
                return;
            }
        }

       
        bool isConsecutive = true;
        int direction = numbers[1] - numbers[0];

        if (Math.Abs(direction) != 1)
        {
            isConsecutive = false;
        }
        else
        {
            for (int i = 1; i < numbers.Count; i++)
            {
                if (numbers[i] - numbers[i - 1] != direction)
                {
                    isConsecutive = false;
                    break;
                }
            }
        }

        if (isConsecutive)
            Console.WriteLine("Consecutive");
        else
            Console.WriteLine("Not Consecutive");
    }
}
