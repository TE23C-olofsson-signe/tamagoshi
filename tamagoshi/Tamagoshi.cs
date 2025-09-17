using System.Runtime.CompilerServices;

public class Tamagoshi
{
    private int hunger;
    private int bordom;
    private List<string> words = new List<string>() { "Hewwo" };
    private bool isAlive;
    public string name;

    public Tamagoshi()
    {

    }

    public void Feed()
    {
        Console.WriteLine($"[{name}] eats and becomes less hungry");
        hunger -= 2;
        if (hunger < 0)
        {
            hunger = 0;
        }
    }

    public void Hi()
    {
        int wordnum = Random.Shared.Next(words.Count);
        Console.WriteLine($"[{name}] says: {words[wordnum]}");
        Reducebordom(); 
    }

    public void Teach(string word)
    {

    }

    public void Tick()
    {
        hunger++;
        bordom++;

        if (hunger > 0 || bordom > 0)
        {
            isAlive = false;
        }
    }

    public void PrintStats()
    {
        Console.WriteLine($"Name: {name} || Hunger: {hunger} || Boredom: {bordom} || Vocabulary: {words.Count} ||  ");
    }

    public bool GetAlive()
    {
        return true;
    }

    public void Reducebordom() 
    {
        
    }
}
