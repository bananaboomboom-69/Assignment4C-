using System;

class Program
{
    static void Main(string[] args)
    {
        // Creating first student object
        Student s1 = new Student();
        s1.name = "John";
        s1.age = 20;
        s1.course = "Computer Science";

        // Creating second student object
        Student s2 = new Student();
        s2.name = "Sara";
        s2.age = 21;
        s2.course = "Information Tech";

        // Display details of s1
        Console.WriteLine("Student 1 Details:");
        Console.WriteLine("Name: " + s1.name);
        Console.WriteLine("Age: " + s1.age);
        Console.WriteLine("Course: " + s1.course);

        Console.WriteLine();

        // Display details of s2
        Console.WriteLine("Student 2 Details:");
        Console.WriteLine("Name: " + s2.name);
        Console.WriteLine("Age: " + s2.age);
        Console.WriteLine("Course: " + s2.course);

        Console.WriteLine();

        // Display static field
        Console.WriteLine("College Name: " + Student.collegeName);
    }
}
