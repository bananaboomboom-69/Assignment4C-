using System;

class Program
{
    static void Main(string[] args)
    {
        // Asking for day input
        Console.Write("Enter a day: ");
        string day = Console.ReadLine();

        DayType type;

        // checking for weekend
        if (day.ToLower() == "friday" || day.ToLower() == "saturday")
        {
            type = DayType.Weekend;
        }
        else
        {
            type = DayType.Weekday;
        }

        Console.WriteLine("It is: " + type);

        Console.WriteLine();

        // creating first book object
        Book book1 = new Book("C# Basics", "John Writer", 20.5);

        // creating second book with changes using with-expression
        Book book2 = book1 with { title = "Advanced C#", price = 25.99 };

        // printing first object
        Console.WriteLine("First Book:");
        Console.WriteLine("Title: " + book1.title);
        Console.WriteLine("Author: " + book1.author);
        Console.WriteLine("Price: " + book1.price);

        Console.WriteLine();

        // deconstructing second object
        var (t, a, p) = book2;

        Console.WriteLine("Second Book (Deconstructed):");
        Console.WriteLine("Title: " + t);
        Console.WriteLine("Author: " + a);
        Console.WriteLine("Price: " + p);
    }
}
