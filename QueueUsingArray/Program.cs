using System;

namespace QueueUsingArray

{
    class Program
    {
        static void Main(string[] args)
        {
            MyQueue mq = new MyQueue(5);
            mq.Enque(19);
            mq.Enque(20);
            mq.Enque(30);
            mq.Enque(40);
            mq.Enque(50);
            mq.Display();
            mq.Deque();
            mq.Peek();
            mq.Display();
        }
    }

    class MyQueue
    {
        int size;
        int front;
        int rear;
        int[] queueArray;

        public MyQueue(int size)
        {
            this.size = size;
            queueArray = new int[size];
            front = 0;
            rear = -1;
        }

        public void Enque(int val)
        {
            if (rear == size - 1)
            {
                Console.WriteLine("The queue is full...");
                return;
            }
            else
            {
                queueArray[++rear] = val;
                Console.WriteLine("The inserted element is: " + val);
            }
        }

        public void Deque()
        {
            if (front > rear)
            {
                Console.WriteLine("The queue is empty...");
                return;
            }
            else
            {
                Console.WriteLine("The deleted element is: " + queueArray[front]);
                front++;
            }
        }

        public void Peek()
        {
            if (front > rear)
            {
                Console.WriteLine("The queue is empty...");
                return;
            }
            else
            {
                Console.WriteLine("The peek element is: " + queueArray[front]);
            }
        }

        public void Display()
        {
            if (front > rear)
            {
                Console.WriteLine("The queue is empty...");
                return;
            }
            else
            {
                Console.WriteLine("The queue elements are:");
                for (int i = front; i <= rear; i++)
                {
                    Console.Write(queueArray[i] + " ");
                }
                Console.WriteLine(); // for newline
            }
        }
    }
}
