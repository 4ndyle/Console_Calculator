using Newtonsoft.Json;

namespace CalculatorLibrary;

public class Calculator
{
    JsonWriter jsonWriter;

    public Calculator()
    {
        StreamWriter logFile = File.CreateText("calcuatorlog.json");
        logFile.AutoFlush = true;
        jsonWriter = new JsonTextWriter(logFile);
        jsonWriter.Formatting = Formatting.Indented;
        jsonWriter.WriteStartObject();
        jsonWriter.WritePropertyName("Operations");
        jsonWriter.WriteStartArray();
    }

    public double DoOperation(double num1, double num2, string operation)
    {
        double result = double.NaN;
        jsonWriter.WriteStartObject();

        jsonWriter.WritePropertyName("Operand1");
        jsonWriter.WriteValue(num1);
        
        jsonWriter.WritePropertyName("Operand2");
        jsonWriter.WriteValue(num2);

        jsonWriter.WritePropertyName("Operation");

        switch (operation)
        {
            case "a":
                result = num1 + num2;
                jsonWriter.WriteValue("Add");
                break;
            case "s":
                result = num1 - num2;
                jsonWriter.WriteValue("Subract");
                break;
            case "m":
                result = num1 * num2;
                jsonWriter.WriteValue("Multiply");
                break;
            case "d":
                if (num2 != 0)
                {
                    result = num1 / num2;
                    jsonWriter.WriteValue("Divide");
                }
                break;
            default:
                break;
        }

        jsonWriter.WritePropertyName("Result");
        jsonWriter.WriteValue(result);

        jsonWriter.WriteEndObject();

        return result;
    }

    public void Finish()
    {
        jsonWriter.WriteEndArray();
        jsonWriter.WriteEndObject();
        jsonWriter.Close();
    } 
}
