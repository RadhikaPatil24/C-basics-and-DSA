using System;
namespace HeapInsertDelete
{

    public class MaxHeap
    {
        private List<int> heap = new List<int>();

        // Insert a new element into the heap
        public void Insert(int value)
        {
            heap.Add(value);
            HeapifyUp(heap.Count - 1);
        }

        // Remove and return the max element (root)
        public int RemoveMax()
        {
            if (heap.Count == 0)
                throw new InvalidOperationException("Heap is empty");

            int max = heap[0];
            heap[0] = heap[heap.Count - 1]; // Move last to root
            heap.RemoveAt(heap.Count - 1);  // Remove last
            HeapifyDown(0); // Restore heap property

            return max;
        }

        // Heapify up: fix the heap going up
        private void HeapifyUp(int index)
        {
            while (index > 0)
            {
                int parentIndex = (index - 1) / 2;

                if (heap[index] > heap[parentIndex])
                {
                    Swap(index, parentIndex);
                    index = parentIndex;
                }
                else
                    break;
            }
        }

        // Heapify down: fix the heap going down
        private void HeapifyDown(int index)
        {
            int lastIndex = heap.Count - 1;

            while (index < heap.Count)
            {
                int leftChild = 2 * index + 1;
                int rightChild = 2 * index + 2;
                int largest = index;

                if (leftChild <= lastIndex && heap[leftChild] > heap[largest])
                    largest = leftChild;

                if (rightChild <= lastIndex && heap[rightChild] > heap[largest])
                    largest = rightChild;

                if (largest != index)
                {
                    Swap(index, largest);
                    index = largest;
                }
                else
                    break;
            }
        }

        private void Swap(int i, int j)
        {
            int temp = heap[i];
            heap[i] = heap[j];
            heap[j] = temp;
        }

        // Utility: print all elements
        public void Print()
        {
            Console.WriteLine("Heap: " + string.Join(", ", heap));
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            MaxHeap maxHeap = new MaxHeap();

            maxHeap.Insert(40);
            maxHeap.Insert(10);
            maxHeap.Insert(30);
            maxHeap.Insert(50);
            maxHeap.Insert(60);

            maxHeap.Print(); // Output: Heap: 60, 50, 30, 10, 40

            Console.WriteLine("Removed Max: " + maxHeap.RemoveMax()); // 60
            maxHeap.Print(); // Output: Heap: 50, 40, 30, 10
        }
    }


}