using System;

namespace DoublyLinkedList
{
    class Program
    {
        static void Main(string[] args)
        {
            LinkedList2 ll = new LinkedList2(null);
            ll.InsertAtBeginning(10);
            ll.InsertAtTheEnd(30);
            ll.InsertAtTheEnd(40);
            ll.Traverse();
            ll.InsertAtIndex(1, 20);
            ll.Traverse();
            ll.DeleteAtIndex(1);
            ll.Traverse();
        }
    }

    class Node2
    {
        public int Data;
        public Node2 Next;
        public Node2 Prev;

        public Node2(int data)
        {
            Data = data;
            Next = null;
            Prev = null;
        }
    }

    class LinkedList2
    {
        private Node2 head;

        public LinkedList2(Node2 head)
        {
            this.head = head;
        }

        public void InsertAtBeginning(int data)
        {
            Node2 newNode = new Node2(data);
            if (head == null)
            {
                head = newNode;
            }
            else
            {
                newNode.Next = head;
                head.Prev = newNode;
                head = newNode;
            }
        }

        public void InsertAtTheEnd(int data)
        {
            Node2 newNode = new Node2(data);
            if (head == null)
            {
                head = newNode;
                return;
            }

            Node2 current = head;
            while (current.Next != null)
            {
                current = current.Next;
            }

            current.Next = newNode;
            newNode.Prev = current;
        }

        public void InsertAtIndex(int index, int val)
        {
            if (index == 0)
            {
                InsertAtBeginning(val);
                return;
            }

            Node2 newNode = new Node2(val);
            Node2 current = head;

            for (int i = 0; i < index - 1; i++)
            {
                if (current == null) return;
                current = current.Next;
            }

            if (current.Next != null)
                current.Next.Prev = newNode;

            newNode.Next = current.Next;
            newNode.Prev = current;
            current.Next = newNode;
        }

        public void DeleteAtIndex(int index)
        {
            if (head == null)
            {
                Console.WriteLine("List is empty...");
                return;
            }

            if (index == 0)
            {
                head = head.Next;
                if (head != null)
                    head.Prev = null;
                return;
            }

            Node2 current = head;
            for (int i = 0; i < index - 1; i++)
            {
                if (current.Next == null) return;
                current = current.Next;
            }

            Node2 toDelete = current.Next;
            if (toDelete == null) return;

            current.Next = toDelete.Next;

            if (toDelete.Next != null)
                toDelete.Next.Prev = current;
        }

        public void Traverse()
        {
            if (head == null)
            {
                Console.WriteLine("List is empty...");
                return;
            }

            Node2 current = head;
            Console.WriteLine("List elements are:");
            while (current != null)
            {
                Console.Write(current.Data + " -> ");
                current = current.Next;
            }
            Console.WriteLine(); // for new line
        }
    }
}
