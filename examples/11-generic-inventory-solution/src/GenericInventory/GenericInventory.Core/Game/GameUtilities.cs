namespace GenericInventory.Core.Game;

public static class GameUtilities
{
    public static void ShowItem<T>(T item) where T : GameItem
    {
        Console.WriteLine($"Przedmiot: {item.Name}");
    }

    public static T ChooseFirst<T>(T first, T second)
    {
        return first;
    }
}
