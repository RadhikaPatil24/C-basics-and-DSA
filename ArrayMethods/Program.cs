using System;
class Program
{
    static void Main(string[] args)
    {
        var arr = new[] { 1, 2, 3, 7, 9 };
        //length
        Console.WriteLine("The lenght of array is: " + arr.Length);

        //clear
        Console.WriteLine("result of clear");
        Array.Clear(arr, 0, 2);
        foreach (var i in arr)
            Console.WriteLine(i);

        //indexof
        Console.WriteLine("result of indexof");
        var index = Array.IndexOf(arr, 9);
        Console.WriteLine(index);

        //copy
        var another = new int[3];
        Array.Copy(arr, another, 3);
        Console.WriteLine("result of copy");
        foreach (var n in another)
        {
            Console.WriteLine(n);
        }

    }
}