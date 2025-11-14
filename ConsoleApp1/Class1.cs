using _123;
using _123.ConsoleApp1;
using System;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter first number: ");
            double n1 = double.Parse(Console.ReadLine());

            Console.Write("Enter second number: ");
            double n2 = double.Parse(Console.ReadLine());

            Console.Write("Enter operation symbol (+, -, *, /): ");
            string symbol = Console.ReadLine();

            Calculation calc = null;

            if (symbol == "+") calc = new Addition();
            else if (symbol == "-") calc = new Subtraction();
            else if (symbol == "*") calc = new Multiplication();
            else if (symbol == "/") calc = new Division();
            else Console.WriteLine("Invalid symbol!");

            if (calc != null)
            {
                calc.Num1 = n1;
                calc.Num2 = n2;
                Console.WriteLine("Result: " + calc.Calculate());
            }

            Console.ReadLine();
        }
    }
}