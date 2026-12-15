namespace GenericInventory.Core.Game;

public class PotionInventory
{
    private List<Potion> items;

    public int Capacity { get; }
    public int Count
    {
        get { return items.Count; }
    }

    public PotionInventory(int capacity)
    {
        Capacity = capacity;
        items = new List<Potion>();
    }

    public bool Add(Potion item)
    {
        if (items.Count >= Capacity)
        {
            return false;
        }

        items.Add(item);
        return true;
    }

    public Potion Get(int index)
    {
        return items[index];
    }

    public void ShowItems()
    {
        for (int i = 0; i < items.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {items[i].Name}");
        }
    }
}
