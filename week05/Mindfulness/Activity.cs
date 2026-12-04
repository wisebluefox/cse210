
using System;
using System.Threading;

public class Activity
{
    private string _name;
    private string _description;
    private int _duration;

    public Activity(string name, string description)
    {
        _name = name;
        _description = description;
        _duration = 0;
    }

    public int GetDuration()
    {
        return _duration;
    }

    public void DisplayStartingMessage()
    {
        Console.Clear();

        Console.WriteLine($"Welcome to the {_name} Activity.");
        Console.WriteLine();
        Console.WriteLine(_description);
        Console.WriteLine();

        Console.Write("How long, in seconds, would you like for your session? ");
        _duration = int.Parse(Console.ReadLine());

        Console.WriteLine();
        Console.WriteLine("Get ready...");
        ShowSpinner(5);//time animation shows
    }

    public void DisplayEndingMessage()
    {
        Console.WriteLine();
        Console.WriteLine("Well done!!");
        ShowSpinner(5);//time animation shows

        Console.WriteLine();
        Console.WriteLine($"You have completed the {_name} Activity!");
        Console.WriteLine($"You completed another {_duration} seconds of mindfulness.");

        ShowSpinner(5);//time animation shows
    }

    public void ShowSpinner(int seconds)
    {
        DateTime startTime = DateTime.Now;
        DateTime endTime = startTime.AddSeconds(seconds);

        string[] animation = {
            "ฅ^•ﻌ•^ฅ",
            "ฅ(^⩊ •マ",
            "(•˕ •マ.ᐟ",
            "/ᐠ. .ᐟ\\ Ⳋ",
            "(╥﹏╥)"
        };

        int i = 0;

        while (DateTime.Now < endTime)
        {
            Console.Write("\r                              \r");
            Console.Write(animation[i]);
            Thread.Sleep(1000); // Animation timer: 1000 = 1 second
            i++;
            if (i >= animation.Length)
            {
                i = 0;
            }
        }

        Console.Write("\r                              \r");
    }

    public void ShowCountDown(int seconds)
    {
        for (int i = seconds; i > 0; i--)
        {
            Console.Write(i);
            Thread.Sleep(1000);
            Console.Write("\b \b");
        }
    }
}
