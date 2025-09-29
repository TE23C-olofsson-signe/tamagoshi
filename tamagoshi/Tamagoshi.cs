using System.Runtime.CompilerServices;

public class Tamagoshi
{
    private int _hunger;
    private int _bordom;
    private List<string> _words = new List<string>() { "Hewwo" };
    private bool _isAlive;
    public string Name;

    public Tamagoshi()
    {
        _isAlive=true; 
    }

    public void Feed()
    {
        Console.WriteLine($"[{Name}] eats and becomes less hungry");
        _hunger -= 2;
        if (_hunger < 0)
        {
            _hunger = 0;
        }
    }

    public void Hi()
    {
        int wordnum = Random.Shared.Next(_words.Count);
        Console.WriteLine($"[{Name}] says: {_words[wordnum]}");
        Reducebordom(); 
    }

    public void Teach(string word)
    {
        Console.WriteLine($"[{Name}] learns: {word}");
        _words.Add(word);
        Reducebordom(); 
    }

    public void Tick()
    {
        _hunger++;
        _bordom++;

        if (_hunger > 0 || _bordom > 0)
        {
            _isAlive = false;
        }
    }

    public void PrintStats()
    {
        Console.WriteLine($"Name: {Name} || Hunger: {_hunger} || Boredom: {_bordom} || Vocabulary: {_words.Count} ||  ");
    }

    public bool GetAlive()
    {
        return _isAlive;
    }

    public void Reducebordom()
    {
        Console.WriteLine($"[{Name}] is less bored");
        _bordom -= 2; 
        if (_bordom<0)
        {
            _bordom = 0; 
        }
    }
}
