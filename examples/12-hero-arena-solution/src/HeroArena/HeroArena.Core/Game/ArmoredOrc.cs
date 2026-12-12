using HeroArena.Core.Game.Interfaces;

namespace HeroArena.Core.Game;

public class ArmoredOrc : GameCharacter, IArmored
{
    public int AttackPower { get; }
    public int Armor { get; }

    public ArmoredOrc(string name, int health, int attackPower, int armor) : base(name, health)
    {
        AttackPower = attackPower;
        Armor = armor;
    }

    public override int Attack()
    {
        return AttackPower;
    }

    public override void TakeDamage(int amount)
    {
        if (amount <= 0)
            return;

        int reducedDamage = amount - Armor;
        if (reducedDamage < 1)
            reducedDamage = 1;

        base.TakeDamage(reducedDamage);
    }
}
