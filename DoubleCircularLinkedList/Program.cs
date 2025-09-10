using System;

namespace DoubleCircularLinkedList
{
    class Program
    {
        static void Main(string[] args)
        {
            MyLinkedList4 ll = new MyLinkedList4(null, null);
            ll.InsertAtBeginning(20);
            ll.InsertAtBeginning(10);
            ll.InsertAtTheEnd(40);
            ll.InsertAtIndex(2, 30);
            ll.Traverse();
            ll.DeleteAtIndex(2);
            ll.Traverse();
        }
    }

    class Node4
    {
        public int Data;
        public Node4 Next;
        public Node4 Prev;

        public Node4(int data)
        {
            Data = data;
            Next = null;
            Prev = null;
        }
    }

    class MyLinkedList4
    {
        private Node4 head;
        private Node4 tail;

        public MyLinkedList4(Node4 head, Node4 tail)
        {
            this.head = head;
            this.tail = tail;
        }

        public void InsertAtBeginning(int data)
        {
            Node4 newNode = new Node4(data);
            if (head == null)
            {
                head = tail = newNode;
                head.Next = head;
                head.Prev = head;
            }
            else
            {
                newNode.Next = head;
                newNode.Prev = tail;
                head.Prev = newNode;
                tail.Next = newNode;
                head = newNode;
            }
        }

        public void InsertAtTheEnd(int data)
        {
            Node4 newNode = new Node4(data);
            if (head == null)
            {
                head = tail = newNode;
                head.Next = head;
                head.Prev = head;
            }
            else
            {
                tail.Next = newNode;
                newNode.Prev = tail;
                newNode.Next = head;
                head.Prev = newNode;
                tail = newNode;
            }
        }

        public void InsertAtIndex(int index, int data)
        {
            Node4 newNode = new Node4(data);
            Node4 current = head;

            for (int i = 0; i < index - 1; i++)
            {
                current = current.Next;
            }

            newNode.Next = current.Next;
            newNode.Prev = current;
            current.Next.Prev = newNode;
            current.Next = newNode;
        }

        public void DeleteAtIndex(int index)
        {
            if (head == null)
            {
                Console.WriteLine("List is empty...");
                return;
            }

            Node4 current = head;

            for (int i = 0; i < index - 1; i++)
            {
                current = current.Next;
            }

            Node4 nodeToDelete = current.Next;
            current.Next = nodeToDelete.Next;
            nodeToDelete.Next.Prev = current;

            // If deleting tail or head
            if (nodeToDelete == tail)
                tail = current;
            if (nodeToDelete == head)
                head = nodeToDelete.Next;
        }

        public void Traverse()
        {
            if (head == null)
            {
                Console.WriteLine("The list is empty...");
                return;
            }

            Node4 current = head;
            Console.WriteLine("Inserted elements are:");
            do
            {
                Console.Write(current.Data + " -> ");
                current = current.Next;
            } while (current != head);

            Console.WriteLine(); // newline
        }
    }
}
