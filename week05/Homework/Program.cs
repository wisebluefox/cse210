
using System;

class Program
{
    static void Main(string[] args)
    {
        // Create a regular Assignment
        Assignment a1 = new Assignment("Samwise Gamgee", "Addition");
        Console.WriteLine(a1.GetSummary());

        // Create a MathAssignment
        MathAssignment a2 = new MathAssignment("Frodo Baggins", "Units of Measurement", "9.23", "50-53");

        Console.WriteLine(a2.GetSummary());
        Console.WriteLine(a2.GetHomeworkList());

        // Create a WritingAssignment
        WritingAssignment a3 = new WritingAssignment("Gandolf the Gray", "History of Middle Earth", "Why Galdolf loves the Hobbits.");

        Console.WriteLine(a3.GetSummary());
        Console.WriteLine(a3.GetWritingInformation());
    }
}
