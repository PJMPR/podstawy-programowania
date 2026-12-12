using HeroArena.Core.Game.Interfaces;

namespace HeroArena.Core.Game;

public class Slime : IAttacker, IDamageable
{
    public string Name { get; }
    public int Health { get; private set; }
    public int AttackPower { get; }
    public bool IsAlive
    {
        get
        {
            return Health > 0;
        }
    }

    public Slime(string name, int health, int attackPower)
    {
        Name = name;
        Health = health;
        AttackPower = attackPower;
    }

    public int Attack()
    {
        return AttackPower;
    }

    public void TakeDamage(int amount)
    {
        if (amount < 0)
            return;

        Health -= amount;
        if (Health < 0)
            Health = 0;
    }
}
