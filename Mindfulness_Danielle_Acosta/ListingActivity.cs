using System;
using System.Collections.Generic;

class ListingActivity : Activity
{
    private static readonly List<string> prompts = new List<string>
    {
        "Who are people that you appreciate?",
        "What are personal strengths of yours?",
        "Who are people that you have helped this week?",
        "When have you felt peace this month?",
        "Who are some of your personal heroes?"
    };

    private Random rand = new Random();

    public ListingActivity()
        : base("Listing Activity",
               "This activity will help you reflect on the good things by listing as many items as you can.")
    {
    }

    protected override void PerformActivity()
    {
        Console.WriteLine(prompts[rand.Next(prompts.Count)]);
        Console.WriteLine("You have a few seconds to think...");
        ShowCountdown(5);

        List<string> items = new List<string>();
        DateTime endTime = DateTime.Now.AddSeconds(GetDuration());
        while (DateTime.Now < endTime)
        {
            Console.Write("Enter an item: ");
            string item = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(item))
                items.Add(item);
        }

        Console.WriteLine($"You listed {items.Count} items!");
    }
}
