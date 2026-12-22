using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    internal class Employee
    {
        public int Id { get; } // read-only property
        public string Name { get; set; }
        public string Department { get; set; }
        public int Salary { get; set; }
        public void DisplayDetails()
        {
            Console.WriteLine($"Id: {Id}"); //getter
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Department: {Department}");
            Console.WriteLine($"Salary: {Salary}");
        }
    }
}
