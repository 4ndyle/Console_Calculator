double num1 = 0;
double num2 = 0;

Console.WriteLine("Console Calculator in C#\r");
Console.WriteLine("------------------------\n");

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

switch(Console.ReadLine()) {
    case "a":
        Console.WriteLine($"{num1} + {num2} = {num1 + num2}");
        break;
    case "s":
        Console.WriteLine($"{num1} - {num2} = {num1 - num2}");
        break;
    case "m": 
        Console.WriteLine($"{num1} * {num2} = {num1 * num2}");
        break;
    case "d":
        while (num2 == 0) {
            Console.WriteLine($"Please enter a non-zero (1-9) number for second operand: ");
            num2 = Convert.ToInt32(Console.ReadLine());
        }

        Console.WriteLine($"{num1} / {num2} = {num1 / num2}");
        break;
    default: 
        Console.WriteLine("Please enter a valid option.");
        break;
}

Console.WriteLine("Press any key to close the Calculator console app...");
Console.ReadKey();