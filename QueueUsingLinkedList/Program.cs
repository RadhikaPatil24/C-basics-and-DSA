using System;

namespace QueueUsingLinkedList

{
    class Program
    {
        static void Main(string[] args)
        {
            MyQueueLL queue = new MyQueueLL();
            queue.Enque(10);
            queue.Enque(20);
            queue.Enque(30);
            queue.Enque(40);
            queue.Enque(50);
            queue.Display();
            queue.Deque();
            queue.Peek();
            queue.Display();
        }
    }

    class NodeQ
    {
        public int Data;
        public NodeQ Next;

        public NodeQ(int data)
        {
            Data = data;
            Next = null;
        }
    }

    class MyQueueLL
    {
        private NodeQ front;
        private NodeQ rear;

        public MyQueueLL()
        {
            front = null;
            rear = null;
        }

        public void Enque(int val)
        {
            NodeQ newNode = new NodeQ(val);
            if (rear == null)
            {
                front = rear = newNode;
            }
            else
            {
                rear.Next = newNode;
                rear = newNode;
            }
        }

        public void Deque()
        {
            if (front == null)
            {
                Console.WriteLine("There is nothing to dequeue...");
                return;
            }

            Console.WriteLine("Deleted element is: " + front.Data);
            front = front.Next;

            if (front == null)
            {
                rear = null;
            }
        }

        public void Peek()
        {
            if (front == null)
            {
                Console.WriteLine("The queue is empty...");
            }
            else
            {
                Console.WriteLine("The peek element is: " + front.Data);
            }
        }

        public void Display()
        {
            if (front == null)
            {
                Console.WriteLine("The queue is empty...");
                return;
            }

            Console.WriteLine("The queue elements are: ");
            NodeQ current = front;
            while (current != null)
            {
                Console.Write(current.Data + " ");
                current = current.Next;
            }
            Console.WriteLine(); // New line
        }
    }
}
