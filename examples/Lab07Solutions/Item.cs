public class Item
{
    public string Name { get; set; }
    public int HealAmount { get; set; }
    public int Quantity { get; set; }

    public Item(string name, int healAmount, int quantity)
    {
        Name = name;
        HealAmount = healAmount;
        Quantity = quantity;
    }

    public bool UseOne()
    {
        if (Quantity <= 0)
        {
            return false;
        }

        Quantity--;
        return true;
    }
}
