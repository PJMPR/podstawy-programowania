namespace GenericInventory.Core.Game;

public class Inventory<T> where T : GameItem
{
    private List<T> items;

    public int Capacity { get; }
    public int Count
    {
        get { return items.Count; }
    }

    public Inventory(int capacity)
    {
        Capacity = capacity;
        items = new List<T>();
    }

    public bool Add(T item)
    {
        if (items.Count >= Capacity)
        {
            return false;
        }

        items.Add(item);
        return true;
    }

    public T Get(int index)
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
