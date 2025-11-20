using System;

class Program
{
    static void Main(string[] args)
    {
        ParameterDemo demo = new ParameterDemo();

        // using ref parameter
        int myNumber = 5;
        demo.Increase(ref myNumber);
        Console.WriteLine("After Increase: " + myNumber);

        // using out parameter
        string fullName;
        demo.GetFullName(out fullName);
        Console.WriteLine("Full Name: " + fullName);

        // using params parameter
        int total = demo.SumAll(2, 4, 6, 8);
        Console.WriteLine("Sum of all numbers: " + total);
    }
}
