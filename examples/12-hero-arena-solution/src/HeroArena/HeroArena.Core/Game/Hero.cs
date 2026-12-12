using HeroArena.Core.Game.Interfaces;

namespace HeroArena.Core.Game;

public class Hero : GameCharacter, IHealable
{
    private int attacksCount;

    public int AttackPower { get; }
    public int MaximumHealth { get; }

    public Hero(string name, int health, int attackPower) : base(name, health)
    {
        MaximumHealth = health;
        AttackPower = attackPower;
    }

    public override int Attack()
    {
        attacksCount++;

        if (attacksCount % 3 == 0)
            return AttackPower * 2;

        return AttackPower;
    }

    public void Heal(int amount)
    {
        if (amount <= 0)
            return;

        Health += amount;
        if (Health > MaximumHealth)
            Health = MaximumHealth;
    }
}
