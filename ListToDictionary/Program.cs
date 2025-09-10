using System;
namespace ListToDictionary
{
    class Program
    {
        static void Main(string[] args)
        {
            Customer customer1 = new Customer()
            {
                Id = 118,
                Name = "Ram",
                Salary = 10000
            };
            Customer customer2 = new Customer()
            {
                Id = 119,
                Name = "Kiran",
                Salary = 5000
            };
            Customer customer3 = new Customer()
            {
                Id = 120,
                Name = "Pavan",
                Salary = 24000
            };
            List<Customer> customer = new List<Customer>();
            customer.Add(customer1);
            customer.Add(customer2);
            customer.Add(customer3);

            Dictionary<int, Customer> dict = customer.ToDictionary(cust => cust.Id, cust => cust);
            foreach (var kvp in dict)
            {
                Console.WriteLine("keys: {0}", kvp.Key);
                Customer cust = kvp.Value;
                Console.WriteLine("ID: {0},Name: {1}, Salary: {2}", cust.Id, cust.Name, cust.Salary);
            }

        }
    }
    public class Customer
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Salary { get; set; }
    }
}

