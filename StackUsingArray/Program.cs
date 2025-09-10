using System;

namespace StackUsingArray
{
    class Program
    {
        static void Main(string[] args)
        {
            MyStack stack = new MyStack(5);

            stack.Push(10);
            stack.Push(20);
            stack.Push(30);
            stack.Push(40);
            stack.Push(50);
            stack.Display();
            stack.Pop();
            stack.Display();
            stack.Peek();
            stack.Display();
        }
    }

    class MyStack
    {
        private int top;
        private int size;
        private int[] stackArray;

        public MyStack(int size)
        {
            this.size = size;
            top = -1;
            stackArray = new int[size];
        }

        public void Push(int data)
        {
            if (top >= size - 1)
            {
                Console.WriteLine("Stack overflow. Cannot push element...");
                return;
            }
            else
            {
                stackArray[++top] = data;
                Console.WriteLine("Pushed element is: " + data);
            }
        }

        public void Pop()
        {
            if (top == -1)
            {
                Console.WriteLine("Stack underflow. Cannot delete element...");
                return;
            }
            else
            {
                Console.WriteLine("Popped element is: " + stackArray[top]);
                top--;
            }
        }

        public void Peek()
        {
            if (top == -1)
            {
                Console.WriteLine("Stack is underflow...");
                return;
            }
            else
            {
                Console.WriteLine("Peek element is: " + stackArray[top]);
            }
        }

        public void Display()
        {
            if (top == -1)
            {
                Console.WriteLine("Stack is underflow...");
                return;
            }
            else
            {
                Console.WriteLine("The elements are:");
                for (int i = top; i >= 0; i--)
                {
                    Console.WriteLine(stackArray[i]);
                }
            }
        }
    }
}
