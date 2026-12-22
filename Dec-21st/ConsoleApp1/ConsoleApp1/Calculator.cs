using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    internal class Calculator
    {
        public void Add(int a, int b)
        {
            Console.WriteLine($"Addition of {a} and {b} is: {a + b}");
        }

        public void Subtract(int a, int b)
        {
            Console.WriteLine($"Subtraction of {a} and {b} is: {a - b}");
        }

        public void Multiply(int a, int b)
        {
            Console.WriteLine($"Multiplication of {a} and {b} is: {a * b}");
        }

        public void Divide(int a, int b)
        {
            Console.WriteLine($"Division of {a} and {b} is: {a / b}");
        }
    }
}
