using System;

public class Calculator
{
    // void method
    public void PrintWelcome()
    {
        Console.WriteLine("Welcome to the Calculator");
    }

    // method that returns addition
    public int Add(int num1, int num2)
    {
        int result = num1 + num2;
        return result;
    }

    // method with optional parameter
    public int Multiply(int num1, int num2 = 1)
    {
        int answer = num1 * num2;
        return answer;
    }
}
