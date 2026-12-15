namespace GenericInventory.Core.Game;

public class WeaponInventory
{
    private List<Weapon> items;

    public int Capacity { get; }
    public int Count
    {
        get { return items.Count; }
    }

    public WeaponInventory(int capacity)
    {
        Capacity = capacity;
        items = new List<Weapon>();
    }

    public bool Add(Weapon item)
    {
        if (items.Count >= Capacity)
        {
            return false;
        }

        items.Add(item);
        return true;
    }

    public Weapon Get(int index)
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
