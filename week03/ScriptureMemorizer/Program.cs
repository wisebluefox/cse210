using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Scripture Memorizer");
        Console.WriteLine();
        Console.WriteLine("Choose a scripture:");
        Console.WriteLine("1. John 3:16");
        Console.WriteLine("2. Proverbs 3:5-6");
        Console.Write("Choose: ");

        string choice = Console.ReadLine();

        Reference reference;
        string text;

        if (choice == "1")
        {
            reference = new Reference("John", 3, 16);

            text = "For God so loved the world that he gave his only " +
                   "begotten Son that whosoever believeth in him should " +
                   "not perish but have everlasting life.";
        }
        else
        {
            reference = new Reference("Proverbs", 3, 5, 6);

            text = "Trust in the Lord with all thine heart and lean not " +
                   "unto thine own understanding. In all thy ways " +
                   "acknowledge him and he shall direct thy paths.";
        }

        Scripture scripture = new Scripture(reference, text);

        string userInput = "";

        while (!scripture.IsCompletelyHidden())
        {
            Console.Clear();

            Console.WriteLine(scripture.GetDisplayText());
            Console.WriteLine();

            Console.WriteLine("Press Enter to hide more words.");
            Console.WriteLine("Type 'quit' to exit.");
            Console.Write(" ");

            userInput = Console.ReadLine();

            if (userInput.ToLower() == "quit")
            {
                break;
            }

            scripture.HideRandomWords(3);
        }

        Console.Clear();

        Console.WriteLine(scripture.GetDisplayText());
        Console.WriteLine();

        if (scripture.IsCompletelyHidden())
        {
            Console.WriteLine("You have hidden every word!");
        }
    }
}

/*
Creativity:
I added two scriptures for the user to choose from instead of memorizing only one scripture.
This gives the user more choices when practicing.

Note to self:
Program class = the main controller.
This is where the program starts.
It communicates with the other classes.

It does NOT hide individual words itself.
It tells the Scripture class to hide words.

Program: Talks to the user and tells other classes what to do -> Manager 
Scripture:  Manages the entire scripture and hides words -> Person organizing the scripture 
Word: Knows its word and whether it's hidden -> Individual flashcard 
Reference: Knows the book, chapter, and verse -> Address label 
*/