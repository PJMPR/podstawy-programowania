using HeroArena.Core.Game;

namespace HeroArena.App;

public class Program
{
    public static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("=== Arena Bohaterów ===");

        Hero hero = new Hero("Ada", 30, 6);
        Slime slime = new Slime("Zielony szlam", 18, 4);

        Battle.Fight(hero, slime);
    }
}
