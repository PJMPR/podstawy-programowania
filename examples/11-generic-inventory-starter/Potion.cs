namespace GenericInventoryStarter;

public class Potion : GameItem
{
    public int Healing { get; }

    public Potion(string name, int healing)
        : base(name)
    {
        Healing = healing;
    }
}
