using _123;
using System;


namespace _123
{
    namespace ConsoleApp1
    {
        abstract class Calculation
        {
            public double Num1;
            public double Num2;
            public abstract double Calculate();
        }

        class Addition : Calculation
        {
            public override double Calculate() => Num1 + Num2;
        }

        class Subtraction : Calculation
        {
            public override double Calculate() => Num1 - Num2;
        }

        class Multiplication : Calculation
        {
            public override double Calculate() => Num1 * Num2;
        }

        class Division : Calculation
        {
            public override double Calculate()
            {
                if (Num2 == 0)
                {
                    System.Console.WriteLine("Cannot divide by zero!");
                    return 0;
                }
                return Num1 / Num2;
            }
        }
    }
}