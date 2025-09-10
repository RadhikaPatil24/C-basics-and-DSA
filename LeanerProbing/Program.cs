using System;

namespace LinearProbing
{
    class Program
    {
        static void Main(string[] args)
        {
            LinearProbingHashTable table = new LinearProbingHashTable(10);

            table.Insert(1, "Apple");
            table.Insert(11, "Banana"); // Will collide with 1 if size = 10
            table.Insert(21, "Cherry"); // May collide again

            Console.WriteLine(table.Get(1));    // Output: Apple
            Console.WriteLine(table.Get(11));   // Output: Banana
            Console.WriteLine(table.Get(21));   // Output: Cherry

            table.Remove(11);
            Console.WriteLine(table.Get(11));   // Output: null
        }
    }

    public class LinearProbingHashTable
    {
        private int size;
        private int count;
        private Entry[] table;

        public LinearProbingHashTable(int capacity)
        {
            size = capacity;
            count = 0;
            table = new Entry[size];
        }

        private int GetIndex(int key)
        {
            return Math.Abs(key.GetHashCode()) % size;
        }

        public void Insert(int key, string value)
        {
            int index = GetIndex(key);
            int originalIndex = index;

            while (table[index] != null && !table[index].IsDeleted && table[index].Key != key)
            {
                index = (index + 1) % size;

                // Infinite loop protection
                if (index == originalIndex)
                    throw new InvalidOperationException("Hash table is full.");
            }

            table[index] = new Entry(key, value);
            count++;
        }

        public string Get(int key)
        {
            int index = GetIndex(key);
            int originalIndex = index;

            while (table[index] != null)
            {
                if (!table[index].IsDeleted && table[index].Key == key)
                    return table[index].Value;

                index = (index + 1) % size;

                if (index == originalIndex)
                    break;
            }

            return null;
        }

        public void Remove(int key)
        {
            int index = GetIndex(key);
            int originalIndex = index;

            while (table[index] != null)
            {
                if (!table[index].IsDeleted && table[index].Key == key)
                {
                    table[index].IsDeleted = true;
                    count--;
                    return;
                }

                index = (index + 1) % size;

                if (index == originalIndex)
                    break;
            }
        }

        private class Entry
        {
            public int Key { get; }
            public string Value { get; set; }
            public bool IsDeleted { get; set; }

            public Entry(int key, string value)
            {
                Key = key;
                Value = value;
                IsDeleted = false;
            }
        }
    }
}
