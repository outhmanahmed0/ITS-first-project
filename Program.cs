using System;

namespace ITSCalculatorProject
{
    class Calculator
    {
        public double Add(double a, double b)
        {
            return a + b;
        }

        public double Subtract(double a, double b)
        {
            return a - b;
        }

        public double Multiply(double a, double b)
        {
            return a * b;
        }

        public double Divide(double a, double b)
        {
            if (b == 0)
            {
                Console.WriteLine("Error: Cannot divide by zero!");
                return 0;
            }
            return a / b;
        }

        public double Sin(double x)
        {
            return Math.Sin(x);
        }

        public double Cos(double x)
        {
            return Math.Cos(x);
        }

        public double Tan(double x)
        {
            return Math.Tan(x);
        }

        public double Sqrt(double x)
        {
            return Math.Sqrt(x);
        }

        public double Pow(double x, double y)
        {
            return Math.Pow(x, y);
        }
    }

    class Program
    {
        static void Main()
        {
            Calculator calc = new Calculator();


            while (true)
            {
                Console.Write("Enter first number (or 'exit'): ");
                string input1 = Console.ReadLine();

                if (input1 == "exit")
                {
                    break;
                }

                double num1;
                bool ok1 = double.TryParse(input1, out num1);
                if (!ok1)
                {
                    Console.WriteLine("Invalid number!");
                    continue;
                }

                Console.Write("Enter operation (+, -, *, /, sin, cos, tan, sqrt, pow): ");
                string op = Console.ReadLine();

                if (op == "exit")
                {
                    break;
                }

                double result = 0;

                if (op == "sin" || op == "cos" || op == "tan" || op == "sqrt")
                {
                    if (op == "sin")
                        result = calc.Sin(num1);
                    else if (op == "cos")
                        result = calc.Cos(num1);
                    else if (op == "tan")
                        result = calc.Tan(num1);
                    else if (op == "sqrt")
                        result = calc.Sqrt(num1);
                }
                else if (op == "+" || op == "-" || op == "*" || op == "/" || op == "pow")
                {
                    Console.Write("Enter second number (or 'exit'): ");
                    string input2 = Console.ReadLine();

                    if (input2 == "exit")
                    {
                        break;
                    }

                    double num2;
                    bool ok2 = double.TryParse(input2, out num2);
                    if (!ok2)
                    {
                        Console.WriteLine("Invalid number!");
                        continue;
                    }

                    if (op == "+")
                        result = calc.Add(num1, num2);
                    else if (op == "-")
                        result = calc.Subtract(num1, num2);
                    else if (op == "*")
                        result = calc.Multiply(num1, num2);
                    else if (op == "/")
                        result = calc.Divide(num1, num2);
                    else if (op == "pow")
                        result = calc.Pow(num1, num2);
                }
                else
                {
                    Console.WriteLine("Unknown operation!");
                    continue;
                }

                Console.WriteLine("Result = " + result);
                Console.WriteLine();
            }

            Console.WriteLine("Goodbye!");
        }
    }
}
