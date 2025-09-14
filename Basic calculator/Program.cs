using System;

namespace Basic_calculator
{
    class Program
    {
        static void Main(string[] args)
        {
            Calculator calc = new Calculator();
            
            Console.WriteLine("=== Simple Interactive Calculator ===");
            Console.WriteLine("Enter 'quit' to exit\n");

            while (true)
            {
                try
                {
                    // Get first number
                    Console.Write("Enter first number: ");
                    string input1 = Console.ReadLine();
                    if (input1.ToLower() == "quit") break;
                    
                    if (!double.TryParse(input1, out double num1))
                    {
                        Console.WriteLine("Invalid number! Please try again.\n");
                        continue;
                    }

                    // Get operation
                    Console.Write("Enter operation (+, -, *, /): ");
                    string op = Console.ReadLine();
                    if (op.ToLower() == "quit") break;

                    // Get second number
                    Console.Write("Enter second number: ");
                    string input2 = Console.ReadLine();
                    if (input2.ToLower() == "quit") break;
                    
                    if (!double.TryParse(input2, out double num2))
                    {
                        Console.WriteLine("Invalid number! Please try again.\n");
                        continue;
                    }

                    // Calculate result
                    double result = 0;
                    switch (op)
                    {
                        case "+":
                            result = calc.Add(num1, num2);
                            break;
                        case "-":
                            result = calc.Subtract(num1, num2);
                            break;
                        case "*":
                            result = calc.Multiply(num1, num2);
                            break;
                        case "/":
                            result = calc.Divide(num1, num2);
                            break;
                        default:
                            Console.WriteLine("Invalid operation! Use +, -, *, or /\n");
                            continue;
                    }

                    Console.WriteLine($"Result: {result}\n");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}\n");
                }
            }

            Console.WriteLine("Goodbye!");
        }
    }
}