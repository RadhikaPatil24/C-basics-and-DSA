using System;

class Program
{
    static void Main(string[] args)
    {
        int[] arr = { 5, 3, 8, 4, 2, 9, 1 };
        Console.Write("Enter the element to search: ");
        int target = int.Parse(Console.ReadLine());

        int index = LinearSearch(arr, target);

        if (index != -1)
            Console.WriteLine($"Element {target} found at index {index}.");
        else
            Console.WriteLine($"Element {target} not found in the array.");
    }

    static int LinearSearch(int[] arr, int target)
    {
        for (int i = 0; i < arr.Length; i++)
        {
            if (arr[i] == target)
                return i;
        }
        return -1; // Not found
    }
}
