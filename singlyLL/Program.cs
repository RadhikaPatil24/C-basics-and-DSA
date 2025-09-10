using System;

namespace singlyLinkedList
{
    class Program
    {
        static void Main(string[] args)
        {
            LinkedList ll = new LinkedList(null);
            ll.InsertAtBeginning(60);
            ll.InsertAtTheEnd(20);
            ll.InsertAtBeginning(5);

            ll.Traverse();
            ll.InsertAtIndex(1, 100);
            ll.Traverse();
            ll.DeleteAtIndex(1);
            ll.Traverse();
        }
    }

    class Node
    {
        public int Data;
        public Node Next;

        public Node(int data)
        {
            Data = data;
            Next = null;
        }
    }

    class LinkedList
    {
        private Node head;

        public LinkedList(Node head)
        {
            this.head = head;
        }

        public void InsertAtBeginning(int data)
        {
            Node newNode = new Node(data);
            newNode.Next = head;
            head = newNode;
        }

        public void InsertAtTheEnd(int data)
        {
            Node newNode = new Node(data);
            if (head == null)
            {
                head = newNode;
            }
            else
            {
                Node current = head;
                while (current.Next != null)
                {
                    current = current.Next;
                }
                current.Next = newNode;
            }
        }

        public void InsertAtIndex(int index, int val)
        {
            Node newNode = new Node(val);
            Node current = head;
            for (int i = 0; i < index - 1; i++)
            {
                if (current == null) return;
                current = current.Next;
            }

            newNode.Next = current.Next;
            current.Next = newNode;
        }

        public void DeleteAtIndex(int index)
        {
            if (head == null) return;

            if (index == 0)
            {
                head = head.Next;
                return;
            }

            Node current = head;
            for (int i = 0; i < index - 1; i++)
            {
                if (current.Next == null) return;
                current = current.Next;
            }

            if (current.Next != null)
            {
                current.Next = current.Next.Next;
            }
        }

        public void Traverse()
        {
            if (head == null)
            {
                Console.WriteLine("The list is empty...");
                return;
            }

            Node current = head;
            Console.WriteLine("Inserted elements are:");
            while (current != null)
            {
                Console.Write(current.Data + " -> ");
                current = current.Next;
            }
            Console.WriteLine(); // newline after the list
        }
    }
}
