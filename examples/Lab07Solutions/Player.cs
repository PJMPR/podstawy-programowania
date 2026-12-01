public class Player
{
    public string Name { get; set; }
    public int Health { get; set; }
    public int MaxHealth { get; set; }
    public int Gold { get; set; }
    public int Level { get; set; }
    public int Experience { get; set; }
    public List<Item> Inventory { get; set; }

    public Player(string name, int maxHealth, int gold)
    {
        Name = name;
        MaxHealth = maxHealth;
        Health = maxHealth;
        Gold = gold;
        Level = 1;
        Experience = 0;
        Inventory = new List<Item>();
    }

    public bool TakeDamage(int damage)
    {
        if (damage <= 0 || !IsAlive())
        {
            return false;
        }

        Health -= damage;

        if (Health < 0)
        {
            Health = 0;
        }

        return true;
    }

    public bool Heal(int amount)
    {
        if (amount <= 0 || !IsAlive())
        {
            return false;
        }

        Health += amount;

        if (Health > MaxHealth)
        {
            Health = MaxHealth;
        }

        return true;
    }

    public bool IsAlive()
    {
        return Health > 0;
    }

    public void AddExperience(int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        Experience += amount;
        int experienceForNextLevel = Level * 100;

        while (Experience >= experienceForNextLevel)
        {
            Experience -= experienceForNextLevel;
            Level++;
            MaxHealth += 20;
            Health = MaxHealth;
            experienceForNextLevel = Level * 100;
        }
    }

    public void AddGold(int amount)
    {
        if (amount > 0)
        {
            Gold += amount;
        }
    }

    public void AddItem(Item item)
    {
        if (item != null)
        {
            Inventory.Add(item);
        }
    }

    public void ShowInventory()
    {
        Console.WriteLine("Ekwipunek:");

        if (Inventory.Count == 0)
        {
            Console.WriteLine("- pusty");
            return;
        }

        for (int i = 0; i < Inventory.Count; i++)
        {
            Item item = Inventory[i];
            Console.WriteLine($"{i + 1}. {item.Name} x{item.Quantity} (+{item.HealAmount} HP)");
        }
    }

    public bool UseItem(int itemNumber)
    {
        int index = itemNumber - 1;

        if (index < 0 || index >= Inventory.Count)
        {
            return false;
        }

        Item item = Inventory[index];

        if (!item.UseOne())
        {
            return false;
        }

        Health += item.HealAmount;

        if (Health > MaxHealth)
        {
            Health = MaxHealth;
        }

        return true;
    }
}
