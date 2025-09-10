using System;
namespace Binary_Search
{
    class Program
    {
        static int BinarySearch(int[] arr, int target)
        {
            int left = 0, rigth = arr.Length - 1;
            while (left < rigth)
            {
                int mid = (left + rigth) / 2;
                if (arr[mid] == target)
                    return mid;
                else if (arr[mid] < target)
                    left = mid + 1;
                else
                    rigth = mid - 1;
            }
            return -1;
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Enter array size: ");
            int n = int.Parse(Console.ReadLine());
            int[] arr = new int[n];
            Console.WriteLine("Enter array elements in sorted : ");
            for (int i = 0; i < n; i++)
            {
                string s = Console.ReadLine();
                arr[i] = int.Parse(s);
            }
            Console.WriteLine("Enter the target item: ");
            int target = int.Parse(Console.ReadLine());
            int result = BinarySearch(arr, target);
            Console.WriteLine(result);
        }
    }
}