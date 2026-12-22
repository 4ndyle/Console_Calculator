
using CalculatorLibrary;
using System.Text.RegularExpressions;

bool endApp = false;
Calculator calculator = new Calculator();

Console.WriteLine("Console Calculator in C#\r");
Console.WriteLine("------------------------\n");

while (!endApp)
{
    double num1 = 0;
    double num2 = 0;

    // get numbers 
    Console.WriteLine("First Number: ");
    string num1Input = Console.ReadLine();

    while (!double.TryParse(num1Input, out num1))
    {
        Console.WriteLine($"Please enter a valid number for first operand: ");
        num1Input = Console.ReadLine();
    }


    Console.WriteLine("Second Number: ");
    string num2Input = Console.ReadLine();

    while (!double.TryParse(num2Input, out num2))
    {
        Console.WriteLine($"Please enter a valid number for second operand: ");
        num2Input = Console.ReadLine();
    }

    // Ask the user to choose an option.
    Console.WriteLine("Choose an option from the following list:");
    Console.WriteLine("\ta - Add");
    Console.WriteLine("\ts - Subtract");
    Console.WriteLine("\tm - Multiply");
    Console.WriteLine("\td - Divide");
    Console.Write("Your option? ");

    string op = Console.ReadLine();

    if (op == null || !Regex.IsMatch(op, "^(a|s|m|d)$") )
    {
        Console.WriteLine("Error: Unrecognized input.");
    }
    else
    {
        try
        {
            double result = double.NaN;
            result = calculator.DoOperation(num1, num2, op);

            if (double.IsNaN(result))
            {
                Console.WriteLine("This operation will result in a mathematical error.");
            }
            else
            {
                Console.WriteLine($"Your result: {result}");
            }

        }
        catch (Exception e)
        {
            Console.WriteLine($"An error occurred: {e.Message}");
        }
    }

    Console.WriteLine("------------------------\n");
    Console.WriteLine("WOuld you like to continue? (y/n): ");

    string answer = Console.ReadLine();

    while (answer != "y" && answer != "n")
    {
        Console.WriteLine("Please enter 'y' or 'n': ");
        answer = Console.ReadLine();
    }

    Console.WriteLine();
    
    if (answer == "n")
    {
        endApp = true;
    }
}

calculator.Finish();

Console.WriteLine("Press any key to close the Calculator console app...");
Console.ReadKey();