using System;
using System.Collections.Generic;

namespace calculatorexample
{

    class CalculatorLogic
    {
        private readonly Dictionary<string, Func<double, double, double>> operations = new Dictionary<string, Func<double, double, double>>
        {
            { "+", (a,b) => a + b },
            { "-", (a,b) => a - b },
            { "*", (a,b) => a * b },
            { "/", (a,b) =>
            {
                if(b == 0)
                {
                    throw new DivideByZeroException("Division by zero is impossible");
                }
                return a / b;
            }
            },
            { "%", (a,b) => a % b },
            { "^", (a,b) => (double)Math.Pow(a,b) }
        };

        public IEnumerable<string> GetOperations()
        {
            return operations.Keys;
        }
        public double Calculate(double a, double b, string operation)
        {
            if (!operations.ContainsKey(operation))
            {
                throw new Exception("invalid operation");
            }
           
            return operations[operation](a, b);
        }
    }
    class CalculatorUI
    {

        double ReadNumberparse(string message)
        {
            while(true)
            {
                Console.Write(message);
                string inputnumber = Console.ReadLine();
                if (double.TryParse(inputnumber, out double inputnumbers))
                {
                    return inputnumbers;
                }

                Console.Write("Please enter a valid number \n");
            }
        }
        void ShowResult(double result)
        {
            Console.WriteLine("Result: " + result);
        }


        public void Calculator0()
        {
            CalculatorLogic logic = new CalculatorLogic();
            while (true)
            {
                try
                {
                    Console.WriteLine($"Available operations: {string.Join(" ", logic.GetOperations())} (exit to exit)");



                    string operation = Console.ReadLine();
                    if(operation?.ToLower() == "exit")
                    {
                        break; 
                    }
                    double a = ReadNumberparse("Enter first number ");
                    double b = ReadNumberparse("Enter second number ");


                    double result = logic.Calculate(a, b, operation);
                    ShowResult(result);
                    

                   

                }

                catch(DivideByZeroException ex)
                {
                    Console.Write(ex.Message);
                }
                catch (Exception ex)
                {
                    Console.Write(ex.Message);
                }

                Console.WriteLine();
                
            }
        }

       
    }

    class class2
    {
        static void Main()
        {
            CalculatorUI lesonsclasse = new CalculatorUI();

            lesonsclasse.Calculator0();
        }

    }
}
