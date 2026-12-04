using System;
using System.Collections.Generic;

public class ListingActivity : Activity
{
    private List<string> _prompts;
    private int _count;

    public ListingActivity()
        : base("Listing",
            "This activity will help you reflect on the good things in your life by having you list as many things as you can.")
    {
        _count = 0;

        _prompts = new List<string>();

        _prompts.Add("Who are people that you appreciate?");
        _prompts.Add("What are personal strengths of yours?");
        _prompts.Add("Who are people that you have helped this week?");
        _prompts.Add("When have you felt the Holy Ghost this month?");
        _prompts.Add("What scripture did you read recently that you felt was for you?");
        _prompts.Add("What is something that made you happy today?");
        _prompts.Add("What are some things you are grateful for?");
        _prompts.Add("What is a blessing you saw in your life today?");
        _prompts.Add("How has God helped you overcome your weaknesses this week?");
        _prompts.Add("How have you felt Gods love for you?");
    }

    public string GetRandomPrompt()
    {
        Random random = new Random();
        int index = random.Next(_prompts.Count);
        return _prompts[index];
    }

    public List<string> GetListFromUser()
    {
        List<string> responses = new List<string>();

        DateTime startTime = DateTime.Now;
        DateTime endTime = startTime.AddSeconds(GetDuration());

        while (DateTime.Now < endTime)
        {
            Console.Write("> ");
            string response = Console.ReadLine();
            if (response != "")
            {
                responses.Add(response);
                _count++;
            }
        }

        return responses;
    }

    public void Run()
    {
        DisplayStartingMessage();

        Console.WriteLine("List as many responses as you can to the following prompt:");
        Console.WriteLine();

        Console.WriteLine($"(♡˙︶˙♡) {GetRandomPrompt()} (♡˙︶˙♡)");

        Console.WriteLine();
        Console.Write("You may begin in: ");
        ShowCountDown(5);

        Console.WriteLine();
        Console.WriteLine("Start listing!");

        List<string> responses = GetListFromUser();

        Console.WriteLine();
        Console.WriteLine($"You listed {_count} items!");

        DisplayEndingMessage();
    }
}
