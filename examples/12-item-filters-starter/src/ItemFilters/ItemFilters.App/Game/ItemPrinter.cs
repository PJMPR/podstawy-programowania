namespace ItemFilters.App.Game;

public static class ItemPrinter
{
    public static void ShowExpensiveItems(List<Item> items)
    {
        for (int i = 0; i < items.Count; i++)
        {
            if (items[i].Price >= 100)
            {
                Console.WriteLine(items[i].Name);
            }
        }
    }

    public static void ShowCheapItems(List<Item> items)
    {
        for (int i = 0; i < items.Count; i++)
        {
            if (items[i].Price < 100)
            {
                Console.WriteLine(items[i].Name);
            }
        }
    }
}
