using System;
using System.Collections.Generic;

namespace Chaining
{
    class Program
    {
        static void Main(string[] args)
        {
            MyHashTable hashTable = new MyHashTable(5);

            hashTable.Insert(1, "Apple");
            hashTable.Insert(6, "Banana"); // Collision with key 1 (if size = 5)
            hashTable.Insert(11, "Cherry"); // Another collision

            Console.WriteLine(hashTable.Get(6)); // Output: Banana
            Console.WriteLine(hashTable.Get(1)); // Output: Apple
            Console.WriteLine(hashTable.Get(11)); // Output: Cherry

            hashTable.Remove(6);
            Console.WriteLine(hashTable.Get(6)); // Output: null
        }
    }

    public class MyHashTable
    {
        private int size;
        private List<Node>[] buckets;

        public MyHashTable(int capacity)
        {
            size = capacity;
            buckets = new List<Node>[size];
            for (int i = 0; i < size; i++)
                buckets[i] = new List<Node>();
        }

        private int GetIndex(int key)
        {
            return Math.Abs(key.GetHashCode()) % size;
        }

        public void Insert(int key, string value)
        {
            int index = GetIndex(key);
            foreach (var node in buckets[index])
            {
                if (node.Key == key)
                {
                    node.Value = value;
                    return;
                }
            }
            buckets[index].Add(new Node(key, value));
        }

        public string Get(int key)
        {
            int index = GetIndex(key);
            foreach (var node in buckets[index])
            {
                if (node.Key == key)
                    return node.Value;
            }
            return null;
        }

        public void Remove(int key)
        {
            int index = GetIndex(key);
            for (int i = 0; i < buckets[index].Count; i++)
            {
                if (buckets[index][i].Key == key)
                {
                    buckets[index].RemoveAt(i);
                    return;
                }
            }
        }
    }

    public class Node
    {
        public int Key { get; set; }
        public string Value { get; set; }

        public Node(int key, string value)
        {
            Key = key;
            Value = value;
        }
    }
}

