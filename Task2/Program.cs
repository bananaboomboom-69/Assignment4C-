using System;

class Program
{
    static void Main(string[] args)
    {
        Calculator calc = new Calculator();

        // calling welcome message
        calc.PrintWelcome();

        // calling add method
        int addResult = calc.Add(5, 10);
        Console.WriteLine("Addition Result: " + addResult);

        // calling multiply with two numbers
        int mulResult1 = calc.Multiply(4, 3);
        Console.WriteLine("Multiply (4 * 3): " + mulResult1);

        // calling multiply with only one number (uses default value)
        int mulResult2 = calc.Multiply(7);
        Console.WriteLine("Multiply (7 * default 1): " + mulResult2);
    }
}
