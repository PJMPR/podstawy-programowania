namespace GenericInventory.Core.Game;

public class Weapon : GameItem
{
    public int Damage { get; }

    public Weapon(string name, int damage)
        : base(name)
    {
        Damage = damage;
    }
}
