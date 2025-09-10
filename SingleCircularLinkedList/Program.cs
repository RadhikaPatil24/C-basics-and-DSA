using System;

namespace SingleCircularLinkedList
{
    class Program
    {
        static void Main(string[] args)
        {
            MyCircularLL ll = new MyCircularLL(null, null);
            ll.InsertAtBeginning(20);
            ll.InsertAtBeginning(10);
            ll.InsertAtTheEnd(40);
            ll.InsertAtIndex(2, 30);
            ll.Traverse();
            ll.DeleteAtIndex(2);
            ll.Traverse();
        }
    }

    class Node3
    {
        public int Data;
        public Node3 Next;

        public Node3(int data)
        {
            Data = data;
            Next = null;
        }
    }

    class MyCircularLL
    {
        private Node3 head;
        private Node3 tail;

        public MyCircularLL(Node3 head, Node3 tail)
        {
            this.head = head;
            this.tail = tail;
        }

        public void InsertAtBeginning(int data)
        {
            Node3 newNode = new Node3(data);
            if (head == null)
            {
                head = newNode;
                tail = newNode;
                tail.Next = head;
            }
            else
            {
                newNode.Next = head;
                tail.Next = newNode;
                head = newNode;
            }
        }

        public void InsertAtTheEnd(int data)
        {
            Node3 newNode = new Node3(data);
            if (head == null)
            {
                head = newNode;
                tail = newNode;
                tail.Next = head;
            }
            else
            {
                tail.Next = newNode;
                newNode.Next = head;
                tail = newNode;
            }
        }

        public void InsertAtIndex(int index, int val)
        {
            Node3 newNode = new Node3(val);
            Node3 current = head;

            for (int i = 0; i < index - 1; i++)
            {
                current = current.Next;
            }

            newNode.Next = current.Next;
            current.Next = newNode;
        }

        public void DeleteAtIndex(int index)
        {
            if (head == null) return;

            Node3 current = head;

            for (int i = 0; i < index - 1; i++)
            {
                current = current.Next;
            }

            current.Next = current.Next.Next;

            // Adjust tail if needed
            if (current.Next == head)
                tail = current;
        }

        public void Traverse()
        {
            if (head == null)
            {
                Console.WriteLine("The list is empty...");
                return;
            }

            Node3 current = head;
            Console.WriteLine("Inserted elements are:");
            do
            {
                Console.Write(current.Data + " -> ");
                current = current.Next;
            } while (current != head);
            Console.WriteLine();
        }
    }
}
