using HeroJournal.Core.Game;
using HeroJournal.Core.Storage;

namespace HeroJournal.App;

public class Program
{
    public static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("=== Dziennik bohaterów ===");

        List<Hero> heroes = new List<Hero>();
        heroes.Add(new Hero("Ada", 1, 120));
        heroes.Add(new Hero("Olek", 2, 210));

        foreach (Hero hero in heroes)
        {
            hero.Show();
        }

        HeroFileStorage storage = new HeroFileStorage("heroes.txt");
        Console.WriteLine("Plik danych: " + storage.FilePath);
        Console.WriteLine("Uzupełnij metody zapisu i odczytu podczas laboratorium.");
    }
}
