using System;

class Program
{
    static void Main(string[] args)
    {
        int[] arr = { 23, 12, 1, 8, 34, 54, 2, 3 };

        Console.WriteLine("Original array:");
        PrintArray(arr);

        ShellSort(arr);

        Console.WriteLine("Sorted array:");
        PrintArray(arr);
    }

    static void ShellSort(int[] arr)
    {
        int n = arr.Length;

        
        for (int gap = n / 2; gap > 0; gap /= 2)
        {
           
            for (int i = gap; i < n; i++)
            {
                int temp = arr[i];
                int j;

                for (j = i; j >= gap && arr[j - gap] > temp; j -= gap)
                {
                    arr[j] = arr[j - gap];
                }

                arr[j] = temp;
            }
        }
    }

    static void PrintArray(int[] arr)
    {
        foreach (int item in arr)
        {
            Console.Write(item + " ");
        }
        Console.WriteLine();
    }
}
