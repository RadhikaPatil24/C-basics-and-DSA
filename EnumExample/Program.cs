using System;
namespace EnumExample
{
    public enum ShippingMethods
    {
        RegularAirMail = 1,
        RegisteredAirMail = 2,
        Express = 3

    }
    class Program
    {
        static void Main(string[] args)
        {
            var method = ShippingMethods.RegularAirMail;
            Console.WriteLine((int)method);

            var methodid = 3;
            Console.WriteLine((ShippingMethods)methodid);
        }
    }
}