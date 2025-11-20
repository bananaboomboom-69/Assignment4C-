using System;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Enter marks: ");
        string marksInput = Console.ReadLine();

        Console.Write("Enter total: ");
        string totalInput = Console.ReadLine();

        int marks;
        int total;

        int.TryParse(marksInput, out marks);
        int.TryParse(totalInput, out total);

        // This is the fix.
        // We change marks to double.
        // Now we get decimal numbers.
        // The math becomes correct.
        double percentage = (double)marks / total * 100;

        Console.WriteLine("Percentage: " + percentage);
    }
}
