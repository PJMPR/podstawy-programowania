Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("=== Demo: interfejsy w C# ===");
Console.WriteLine();

List<IInteractable> objects = new()
{
    new TreasureChest(),
    new Door(),
    new Enemy()
};

Console.WriteLine("Obiekty obsługiwane przez wspólny interfejs:");
foreach (IInteractable obj in objects)
{
    Console.WriteLine($"- {obj.Name}: {obj.Interact()}");
}

Console.WriteLine();
Console.WriteLine("Interfejs jako parametr metody:");
ShowInteraction(new Door());

Console.WriteLine();
Player player = new("Ada");
List<IPlayerInteractable> playerInteractions = new()
{
    new TreasureChest(),
    new KeyItem(),
    new LockedDoor()
};

Console.WriteLine($"Interakcje gracza {player.Name}:");
foreach (IPlayerInteractable interactable in playerInteractions)
{
    Console.WriteLine($"- {interactable.Interact(player)}");
}

Console.WriteLine($"Liczba zebranych skarbów: {player.CollectedTreasures}");
Console.WriteLine($"Gracz ma klucz: {player.HasKey}");

static void ShowInteraction(IInteractable target)
{
    Console.WriteLine(target.Interact());
}

public interface IInteractable
{
    string Name { get; }
    string Interact();
}

public interface IPlayerInteractable
{
    string Interact(Player player);
}

public interface IDamageable
{
    void TakeDamage(int amount);
}

public sealed class TreasureChest : IInteractable, IPlayerInteractable
{
    private bool isOpen;
    private bool isCollected;

    public string Name => "Skrzynia";

    public string Interact()
    {
        if (isOpen)
            return "Skrzynia jest już otwarta.";

        isOpen = true;
        return "Otwierasz skrzynię.";
    }

    public string Interact(Player player)
    {
        if (isCollected)
            return "Skrzynia jest pusta.";

        isCollected = true;
        player.CollectTreasure();
        return "Zebrano skarb.";
    }
}

public sealed class Door : IInteractable
{
    private bool isOpen;

    public string Name => "Drzwi";

    public string Interact()
    {
        isOpen = !isOpen;
        return isOpen ? "Drzwi się otwierają." : "Drzwi się zamykają.";
    }
}

public sealed class LockedDoor : IPlayerInteractable
{
    public string Interact(Player player)
    {
        return player.HasKey
            ? "Drzwi otwierają się dzięki znalezionemu kluczowi."
            : "Drzwi są zamknięte. Najpierw znajdź klucz.";
    }
}

public sealed class KeyItem : IPlayerInteractable
{
    private bool isCollected;

    public string Interact(Player player)
    {
        if (isCollected)
            return "Klucz został już zebrany.";

        isCollected = true;
        player.CollectKey();
        return "Zebrano klucz.";
    }
}

public sealed class Enemy : IInteractable, IDamageable
{
    public string Name => "Wróg";

    public string Interact()
    {
        return "Wróg zauważa gracza.";
    }

    public void TakeDamage(int amount)
    {
        Console.WriteLine($"Wróg otrzymuje {amount} obrażeń.");
    }
}

public sealed class Player
{
    public Player(string name)
    {
        Name = name;
    }

    public string Name { get; }
    public int CollectedTreasures { get; private set; }
    public bool HasKey { get; private set; }

    public void CollectTreasure()
    {
        CollectedTreasures++;
    }

    public void CollectKey()
    {
        HasKey = true;
    }
}
