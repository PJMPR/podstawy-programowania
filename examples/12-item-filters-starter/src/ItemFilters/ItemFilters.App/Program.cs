using ItemFilters.App.Game;

namespace ItemFilters.App;

public class Program
{
    public static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("=== Przedmioty w sklepie ===");

        List<Item> items = new List<Item>
        {
            new Item("Mikstura", 20),
            new Item("Miecz", 120),
            new Item("Tarcza", 90),
            new Item("Zbroja", 180)
        };

        Console.WriteLine("\nDrogie przedmioty:");
        ItemPrinter.ShowExpensiveItems(items);

        Console.WriteLine("\nTanie przedmioty:");
        ItemPrinter.ShowCheapItems(items);
    }
}
