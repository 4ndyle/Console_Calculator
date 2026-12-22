using System.Diagnostics;
namespace CalculatorLibrary;

public class Calculator
{
    public Calculator()
    {
        StreamWriter logFIle = File.CreateText("calcuatorlog.txt");
        Trace.Listeners.Add(new TextWriterTraceListener(logFIle));
        Trace.AutoFlush = true;
        Trace.WriteLine("Starting Calculator Log");
        Trace.WriteLine($"Started {System.DateTime.Now.ToString()}");
    }

    public double DoOperation(double num1, double num2, string operation)
    {
        double result = double.NaN;

        switch (operation)
        {
            case "a":
                result = num1 + num2;
                Trace.WriteLine($"{num1} + {num2} = {result}");
                break;
            case "s":
                result = num1 - num2;
                Trace.WriteLine($"{num1} - {num2} = {result}");
                break;
            case "m":
                result = num1 * num2;
                Trace.WriteLine($"{num1} * {num2} = {result}");
                break;
            case "d":
                if (num2 != 0)
                {
                    result = num1 / num2;
                    Trace.WriteLine($"{num1} / {num2} = {result}");
                }
                break;
            default:
                break;
        }

        return result;
    }
}
