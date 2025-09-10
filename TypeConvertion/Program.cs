using System;
class Program
{
    static void Main(string[] args)
    {
        int num = 100;
        double d = num;  
        Console.WriteLine(d);

        double d1 = 123.45;
        int num1 = (int)d; 
        Console.WriteLine(num);

        string s = "25";
        int num2 = Convert.ToInt32(s);
        Console.WriteLine(num + 5);

        int number = int.Parse("123");
        Console.WriteLine(number) ;



        int x = 10;
        object obj = x;        
        int y = (int)obj;
        Console.WriteLine(y);
    }
}