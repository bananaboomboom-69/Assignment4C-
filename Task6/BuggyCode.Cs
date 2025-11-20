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

        // This gives wrong answer.
        // Because marks and total are whole numbers.
        // Whole numbers lose decimals when dividing.
        // So the math becomes wrong.
        double percentage = marks / total * 100;

        Console.WriteLine("Percentage: " + percentage);
    }
}
