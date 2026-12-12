using System;
using System.Collections.Generic;
using System.IO;

public class GoalManager
{
    private List<Goal> _goals = new List<Goal>();
    private int _score = 0;

    public void Start()
    {
        int choice = 0;

        while (choice != 6)
        {
            DisplayPlayerInfo();

            Console.WriteLine();
            Console.WriteLine("1. Create New Goal");
            Console.WriteLine("2. List Goals");
            Console.WriteLine("3. Record Goal Event");
            Console.WriteLine("4. Save Goals");
            Console.WriteLine("5. Load Goals");
            Console.WriteLine("6. Quit");
            Console.Write("Select a choice: ");

            choice = int.Parse(Console.ReadLine());

            if (choice == 1)
            {
                CreateGoal();
            }
            else if (choice == 2)
            {
                ListGoalDetails();
            }
            else if (choice == 3)
            {
                RecordEvent();
            }
            else if (choice == 4)
            {
                SaveGoals();
            }
            else if (choice == 5)
            {
                LoadGoals();
            }
            else if (choice == 6)
            {
                Console.WriteLine("Thank you for playing Eternal Quest!");
            }
            else
            {
                Console.WriteLine("Please select a valid option.");
            }
        }
    }

    // Displays the score and the player's quest level.
    public void DisplayPlayerInfo()
    {
        string level = "New Adventurer";

        if (_score >= 10000)
        {
            level = "God Tier Level Adventurer";
        }
        else if (_score >= 5000)
        {
            level = "SS Level Adventurer";
        }
        else if (_score >= 1000)
        {
            level = "S Level Adventurer ";
        }

        Console.WriteLine();
        Console.WriteLine("~ . ~ . ~ ETERNAL QUEST ~ . ~ . ~");
        Console.WriteLine($"Your Score: {_score}");
        Console.WriteLine($"Your Level: {level}");
        Console.WriteLine("~ . ~ . ~ . ~ . ~ . ~");
    }

    public void ListGoalNames()
    {
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetShortName()}");
        }
    }

    public void ListGoalDetails()
    {
        Console.WriteLine();
        Console.WriteLine("Your Goals:");

        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
        }

        if (_goals.Count == 0)
        {
            Console.WriteLine("You have not created any goals yet. An adventurer with no goals is just a dreamer...");
        }
    }

    public void CreateGoal()
    {
        Console.WriteLine();
        Console.WriteLine("What type of goal would you like to create?");
        Console.WriteLine("1. Simple Goal");
        Console.WriteLine("2. Eternal Goal");
        Console.WriteLine("3. Checklist Goal");
        Console.Write("Select a choice: ");

        int choice = int.Parse(Console.ReadLine());
        if (choice < 1 || choice > 3)
        {
            Console.WriteLine("Invalid goal type.");
            return;
        }

        Console.Write("Enter the goal name: ");
        string name = Console.ReadLine();

        Console.Write("Enter the goal description: ");
        string description = Console.ReadLine();

        Console.Write("Enter the points you think this goal is worth: ");
        int points = int.Parse(Console.ReadLine());

        if (choice == 1)
        {
            SimpleGoal goal = new SimpleGoal(name, description, points);
            _goals.Add(goal);
        }
        else if (choice == 2)
        {
            EternalGoal goal = new EternalGoal(name, description, points);
            _goals.Add(goal);
        }
        else if (choice == 3)
        {
            Console.Write("How many times must you complete this goal? ");
            int target = int.Parse(Console.ReadLine());

            Console.Write("How many bonus points will you receive? ");
            int bonus = int.Parse(Console.ReadLine());

            ChecklistGoal goal = new ChecklistGoal(
                name, description, points, target, bonus);

            _goals.Add(goal);
        }

        Console.WriteLine("Your new goal has been created! What excitement!");
    }

    public void RecordEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("You do not have any goals to record. Glad doing business with you!");
            return;
        }

        ListGoalDetails();

        Console.Write("Which goal did you accomplish? Don't keep me waiting... ");
        int choice = int.Parse(Console.ReadLine());

        if (choice > 0 && choice <= _goals.Count)
        {
            int points = _goals[choice - 1].RecordEvent();

            _score += points;

            if (points > 0)
            {
                Console.WriteLine($"Congratulations! You earned {points} points! Are you a wizard Harry?");
            }
            else
            {
                Console.WriteLine("This goal is already complete. You were faster than Froda on his journey to Gondor!");
            }
        }
        else
        {
            Console.WriteLine("Invalid goal number fool of a Took.");
        }
    }

    public void SaveGoals()
    {
        Console.Write("Enter the filename you would like to save fellow adventurer: ");
        string filename = Console.ReadLine();

        using (StreamWriter outputFile = new StreamWriter(filename))
        {
            outputFile.WriteLine(_score);

            foreach (Goal goal in _goals)
            {
                outputFile.WriteLine(goal.GetStringRepresentation());
            }
        }

        Console.WriteLine("Your goals have been saved fellow adventurer!");
    }

    public void LoadGoals()
    {
        Console.Write("Enter the filename you would like to load fellow adventurer: ");
        string filename = Console.ReadLine();

        if (File.Exists(filename))
        {
            string[] lines = File.ReadAllLines(filename);

            _goals.Clear();

            _score = int.Parse(lines[0]);

            for (int i = 1; i < lines.Length; i++)
            {
                string[] parts = lines[i].Split('|');

                string type = parts[0];
                string name = parts[1];
                string description = parts[2];
                int points = int.Parse(parts[3]);

                if (type == "SimpleGoal")
                {
                    SimpleGoal goal = new SimpleGoal(
                        name, description, points);

                    if (bool.Parse(parts[4]))
                    {
                        goal.RecordEvent();
                    }

                    _goals.Add(goal);
                }
                else if (type == "EternalGoal")
                {
                    EternalGoal goal = new EternalGoal(
                        name, description, points);

                    _goals.Add(goal);
                }
                else if (type == "ChecklistGoal")
                {
                    int completed = int.Parse(parts[4]);
                    int target = int.Parse(parts[5]);
                    int bonus = int.Parse(parts[6]);

                    ChecklistGoal goal = new ChecklistGoal(
                        name, description, points, target, bonus);

                    for (int j = 0; j < completed; j++)
                    {
                        goal.RecordEvent();
                    }

                    _goals.Add(goal);
                }
            }

            Console.WriteLine("Your goals have been loaded!");
        }
        else
        {
            Console.WriteLine("File not found.");
        }
    }
}
