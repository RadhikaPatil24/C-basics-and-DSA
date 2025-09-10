using System;
using System.Collections.Generic;

class Program
{
    private List<int> heap = new List<int>();

    // Insert into heap (with heapify-up)
    private void Insert(int value)
    {
        heap.Add(value);
        int index = heap.Count - 1;

        while (index > 0)
        {
            int parent = (index - 1) / 2;

            if (heap[parent] >= heap[index])
                break;

            Swap(index, parent);
            index = parent;
        }
    }

    // Remove and return max (root), then heapify-down
    private int RemoveMax()
    {
        if (heap.Count == 0)
            throw new InvalidOperationException("Heap is empty");

        int max = heap[0];
        heap[0] = heap[heap.Count - 1];
        heap.RemoveAt(heap.Count - 1);
        HeapifyDown(0);

        return max;
    }

    private void HeapifyDown(int index)
    {
        int lastIndex = heap.Count - 1;

        while (index < heap.Count)
        {
            int left = 2 * index + 1;
            int right = 2 * index + 2;
            int largest = index;

            if (left <= lastIndex && heap[left] > heap[largest])
                largest = left;

            if (right <= lastIndex && heap[right] > heap[largest])
                largest = right;

            if (largest == index)
                break;

            Swap(index, largest);
            index = largest;
        }
    }

    private void Swap(int i, int j)
    {
        int temp = heap[i];
        heap[i] = heap[j];
        heap[j] = temp;
    }

    public int[] Sort(int[] array)
    {
        // Build heap from array (inserts)
        foreach (var item in array)
            Insert(item);

        // Extract max and insert from end
        int[] result = new int[array.Length];
        for (int i = array.Length - 1; i >= 0; i--)
            result[i] = RemoveMax();

        return result;
    }

    static void Main()
    {
        int[] array = { 12, 11, 13, 5, 6, 7 };
        Program sorter = new Program();

        Console.WriteLine("Original array: " + string.Join(", ", array));

        int[] sorted = sorter.Sort(array);

        Console.WriteLine("Sorted array: " + string.Join(", ", sorted));
    }
}
