using System;

namespace StackUsingLinkedList
{
    class Program
    {
        static void Main(string[] args)
        {
            MyStack stack = new MyStack();
            stack.Push(10);
            stack.Push(20);
            stack.Push(30);
            stack.Push(40);
            stack.Display();
            stack.Pop();
            stack.Display();
            stack.Peek();
        }
    }

    class NodeS
    {
        public int Data;
        public NodeS Next;

        public NodeS(int data)
        {
            Data = data;
            Next = null;
        }
    }

    class MyStack
    {
        private NodeS top = null;

        public void Push(int val)
        {
            NodeS newNode = new NodeS(val);
            newNode.Next = top;
            top = newNode;
            Console.WriteLine("Pushed element is: " + newNode.Data);
        }

        public void Pop()
        {
            if (top == null)
            {
                Console.WriteLine("The stack is empty...");
                return;
            }
            else
            {
                Console.WriteLine("Popped element is: " + top.Data);
                top = top.Next;
            }
        }

        public void Peek()
        {
            if (top == null)
            {
                Console.WriteLine("The stack is empty...");
                return;
            }
            else
            {
                Console.WriteLine("The peek value is: " + top.Data);
            }
        }

        public void Display()
        {
            if (top == null)
            {
                Console.WriteLine("The stack is empty...");
                return;
            }
            else
            {
                Console.WriteLine("The stack elements are:");
                NodeS temp = top;
                while (temp != null)
                {
                    Console.Write(temp.Data + " ");
                    temp = temp.Next;
                }
                Console.WriteLine(); // newline after printing
            }
        }
    }
}
