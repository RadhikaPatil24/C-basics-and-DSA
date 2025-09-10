using System;

class Program
{
    static void Main(string[] args)
    {
        int[] arr = { 10, 7, 8, 9, 1, 5 };
        Console.WriteLine("Original array:");
        PrintArray(arr);

        QuickSort(arr, 0, arr.Length - 1);

        Console.WriteLine("Sorted array:");
        PrintArray(arr);
    }

    static void QuickSort(int[] arr, int low, int high)
    {
        if (low < high)
        {
            int pi = Partition(arr, low, high);  // Use first element as pivot
            QuickSort(arr, low, pi - 1);         // Before partition
            QuickSort(arr, pi + 1, high);        // After partition
        }
    }

    static int Partition(int[] arr, int low, int high)
    {
        int pivot = arr[low]; // First element as pivot
        int i = low + 1;

        for (int j = low + 1; j <= high; j++)
        {
            if (arr[j] < pivot)
            {
                Swap(arr, i, j);
                i++;
            }
        }

        Swap(arr, low, i - 1); // Place pivot at correct position
        return i - 1;
    }

    static void Swap(int[] arr, int i, int j)
    {
        int temp = arr[i];
        arr[i] = arr[j];
        arr[j] = temp;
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
