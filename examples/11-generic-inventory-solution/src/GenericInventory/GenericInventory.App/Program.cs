using GenericInventory.Core.Conversion;
using GenericInventory.Core.Game;
using GenericInventory.Core.Storage;

namespace GenericInventory.App;

public class Program
{
    public static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("=== Ekwipunek bohatera ===");

        Inventory<Weapon> weapons = new Inventory<Weapon>(2);
        weapons.Add(new Weapon("Miecz strażnika", 8));
        weapons.Add(new Weapon("Topór orka", 11));

        Inventory<Potion> potions = new Inventory<Potion>(2);
        potions.Add(new Potion("Mała mikstura", 10));
        potions.Add(new Potion("Duża mikstura", 25));

        Console.WriteLine("\nBronie:");
        weapons.ShowItems();

        Console.WriteLine("\nMikstury:");
        potions.ShowItems();

        Weapon selectedWeapon = weapons.Get(0);
        Potion selectedPotion = potions.Get(0);

        Console.WriteLine($"\nWybrana broń zadaje {selectedWeapon.Damage} obrażeń.");
        Console.WriteLine($"Wybrana mikstura leczy {selectedPotion.Healing} HP.");

        Console.WriteLine("\nMetoda generyczna:");
        GameUtilities.ShowItem(selectedWeapon);
        GameUtilities.ShowItem(selectedPotion);

        Weapon firstChoice = GameUtilities.ChooseFirst(
            selectedWeapon,
            new Weapon("Łuk zwiadowcy", 7));
        Console.WriteLine($"Pierwszy wybór: {firstChoice.Name}");

        bool added = weapons.Add(new Weapon("Sztylet", 4));
        if (!added)
        {
            Console.WriteLine("Nie można dodać sztyletu: ekwipunek broni jest pełny.");
        }

        Console.WriteLine("\n=== Przykład 1: generyczny magazyn ===");

        IStorage<string> source = new MemoryStorage<string>("Wiadomość do skopiowania");
        IStorage<string> destination = new MemoryStorage<string>("Pusty magazyn");

        StorageUtilities.Copy(source, destination);
        Console.WriteLine(destination.Load());

        Console.WriteLine("\n=== Przykład 2: generyczna konwersja ===");

        string[] words = { "miecz", "mikstura", "tarcza" };
        IConverter<string, int> converter = new TextLengthConverter();
        List<int> lengths = ConversionUtilities.ConvertAll(words, converter);

        for (int i = 0; i < words.Length; i++)
        {
            Console.WriteLine($"{words[i]} -> {lengths[i]} znaków");
        }
    }
}
