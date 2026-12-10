using System; 
public class Calculator
{
    public double Calculate(string expression)
    {
        string[] parts = expression.Split(' ');
        double num1 = double.Parse(parts[0]);
        string op = parts[1];
        double num2 = double.Parse(parts[2]);
        switch (op)
        {
            case "+":
                return num1 + num2;
            case "-":
                return num1 - num2;
            case "*":
                return num1 * num2;
            case "/":
                if (num2 == 0) throw new DivideByZeroException("Cannot divide by zero");
                return num1 / num2;
            default:
                throw new ArgumentException("Uniknow operatiom");
        }
    }
}
