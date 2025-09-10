using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Training.Assessment
{
   class Problem1
    {
        public static void SubArray(int[] arr, int target)
        {
            int start = 0; int sum = 0;
            for (int end = 0; end < arr.Length; end++)
            {
                sum += arr[end];

                while (sum > target && start < end)
                {
                    sum -= arr[start];
                    start++;
                }
                if (sum == target)
                {
                    Console.WriteLine("The sub array is: ");
                    for (int i = start; i <= end; i++)
                    {
                        Console.Write(arr[i] + " ");

                    }
                    Console.WriteLine();
                    return;
                }

            }
            Console.WriteLine("Sub Array Not Found..");
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Enter Array size: ");
            int n = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter array elements : ");
            int[] arr = new int[n];
            for (int i = 0; i < n; i++)
            {
                string st = Console.ReadLine();
                arr[i] = int.Parse(st);
            }
            Console.WriteLine("Enter Target: ");
            int target = int.Parse(Console.ReadLine());
            SubArray(arr, target);
        }
    }
}
