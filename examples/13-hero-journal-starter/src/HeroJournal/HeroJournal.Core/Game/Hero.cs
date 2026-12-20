namespace HeroJournal.Core.Game;

public class Hero
{
    public string Name { get; }
    public int Level { get; }
    public int Points { get; }

    public Hero(string name, int level, int points)
    {
        Name = name;
        Level = level;
        Points = points;
    }

    public void Show()
    {
        Console.WriteLine(Name + " | poziom: " + Level + " | punkty: " + Points);
    }

    // TODO (zadanie 3): dodaj metodę ToFileLine().
}
