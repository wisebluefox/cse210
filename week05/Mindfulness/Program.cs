using System;
using System.Threading;

class Program
{
    static void Main(string[] args)
    {
        string choice = "";
        int breathingCount = 0;
        int reflectingCount = 0;
        int listingCount = 0;

        while (choice != "4")
        {
            Console.Clear();

            Console.WriteLine("Menu Options:");
            Console.WriteLine("1. Start Breathing Activity");
            Console.WriteLine("2. Start Reflecting Activity");
            Console.WriteLine("3. Start Listing Activity");
            Console.WriteLine("4. Quit");
            Console.WriteLine();

            // Display session statistics
            Console.WriteLine("Your Activity Progress:");
            Console.WriteLine($"Breathing: {breathingCount}");
            Console.WriteLine($"Reflecting: {reflectingCount}");
            Console.WriteLine($"Listing: {listingCount}");

            Console.WriteLine();
            Console.Write("Select a choice from the menu: ");

            choice = Console.ReadLine();

            if (choice == "1")
            {
                BreathingActivity breathing = new BreathingActivity();

                breathing.Run();

                breathingCount++;
            }
            else if (choice == "2")
            {
                ReflectingActivity reflecting = new ReflectingActivity();

                reflecting.Run();

                reflectingCount++;
            }
            else if (choice == "3")
            {
                ListingActivity listing = new ListingActivity();

                listing.Run();

                listingCount++;
            }
            else if (choice == "4")
            {
                Console.WriteLine();
                Console.WriteLine("Thank you for using the Mindfulness Program!");
            }
            else
            {
                Console.WriteLine();
                Console.WriteLine("Invalid choice. Please select 1, 2, 3, or 4.");
                Thread.Sleep(2000);
            }
        }
    }
}

  // Creativity: Track how many times each activity is completed during the current program session.
  //added japanese kaomojis animation while loading