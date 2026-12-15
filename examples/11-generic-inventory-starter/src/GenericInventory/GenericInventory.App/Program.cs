using GenericInventory.Core.Game;

namespace GenericInventory.App;

public class Program
{
    public static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("=== Ekwipunek bohatera ===");

        WeaponInventory weapons = new WeaponInventory(2);
        weapons.Add(new Weapon("Miecz strażnika", 8));
        weapons.Add(new Weapon("Topór orka", 11));

        PotionInventory potions = new PotionInventory(2);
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

        bool added = weapons.Add(new Weapon("Sztylet", 4));
        if (!added)
        {
            Console.WriteLine("Nie można dodać sztyletu: ekwipunek broni jest pełny.");
        }
    }
}
