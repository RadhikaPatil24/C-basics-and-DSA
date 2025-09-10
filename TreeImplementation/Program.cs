using System;
namespace TreeImplementation
{
   

    class Program
    {
        static void Main(string[] args)
        {
            BinarySearchTree bst = new BinarySearchTree();

            // Insert nodes
            bst.Insert(50);
            bst.Insert(30);
            bst.Insert(70);
            bst.Insert(20);
            bst.Insert(40);
            bst.Insert(60);
            bst.Insert(80);

            Console.WriteLine("In-order traversal before deletion:");
            bst.InOrder();  // Output should be: 20 30 40 50 60 70 80

            // Remove a node
            bst.Remove(50);

            Console.WriteLine("In-order traversal after deleting 50:");
            bst.InOrder();  // Output will change depending on how deletion is handled
        }
    }

    public class Node
    {
        public int Value;
        public Node Left, Right;

        public Node(int value)
        {
            Value = value;
            Left = Right = null;
        }
    }

    public class BinarySearchTree
    {
        public Node Root;

        public void Insert(int value)
        {
            Root = Insert(Root, value);
        }

        private Node Insert(Node node, int value)
        {
            if (node == null) return new Node(value);

            if (value < node.Value)
                node.Left = Insert(node.Left, value);
            else if (value > node.Value)
                node.Right = Insert(node.Right, value);

            return node;
        }

        public void Remove(int value)
        {
            Root = Remove(Root, value);
        }

        private Node Remove(Node node, int value)
        {
            if (node == null) return null;

            if (value < node.Value)
            {
                node.Left = Remove(node.Left, value);
            }
            else if (value > node.Value)
            {
                node.Right = Remove(node.Right, value);
            }
            else
            {
                // Case 1: No child
                if (node.Left == null && node.Right == null)
                    return null;

                // Case 2: One child
                if (node.Left == null)
                    return node.Right;
                else if (node.Right == null)
                    return node.Left;

                // Case 3: Two children
                Node successor = FindMin(node.Right);
                node.Value = successor.Value;
                node.Right = Remove(node.Right, successor.Value);
            }

            return node;
        }

        private Node FindMin(Node node)
        {
            while (node.Left != null)
                node = node.Left;
            return node;
        }

        public void InOrder()
        {
            InOrderTraversal(Root);
            Console.WriteLine();
        }

        private void InOrderTraversal(Node node)
        {
            if (node != null)
            {
                InOrderTraversal(node.Left);
                Console.Write(node.Value + " ");
                InOrderTraversal(node.Right);
            }
        }
    }

}