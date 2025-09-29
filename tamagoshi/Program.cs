using System.Runtime.CompilerServices;
using System.Runtime.ConstrainedExecution;

Console.WriteLine("Welcome to Tamagoshi");

Tamagoshi myTama = new Tamagoshi();

Console.WriteLine("Please choos a name for your Tamagoshi");
myTama.Name = Console.ReadLine();

Console.WriteLine($"Great! {myTama.Name} is a beutiful name ");
Console.WriteLine("Press any key to continue");
Console.ReadKey();

while (myTama.GetAlive() == true)
{
    Console.Clear();
    myTama.PrintStats();

    Console.WriteLine("Now what do you want to do?");
    Console.WriteLine($"1. Teach {myTama.Name} a new word");
    Console.WriteLine($"2. talk to {myTama.Name}");
    Console.WriteLine($"3. Feed {myTama.Name}");
    Console.WriteLine($"4. do nothing");

    string doWhat = Console.ReadLine();
    if (doWhat == "1")
    {
        Console.WriteLine("What word?");
        string word = Console.ReadLine();
        myTama.Teach(word);
    }
    else if (doWhat == "2")
    {
        myTama.Hi();
    }
    else if (doWhat == "3")
    {
        myTama.Feed();
    }
    else
    {
        Console.WriteLine("Press ENTER to continue");
        Console.ReadLine();
    }
}

Console.WriteLine($"OH NO! {myTama.Name} is dead");
Console.WriteLine("Press ENTER to quit");

Console.ReadLine(); 