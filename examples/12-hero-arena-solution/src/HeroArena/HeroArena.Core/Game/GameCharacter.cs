using HeroArena.Core.Game.Interfaces;

namespace HeroArena.Core.Game;

public class GameCharacter : IAttacker, IDamageable
{
    public string Name { get; }
    public int Health { get; protected set; }
    public bool IsAlive
    {
        get
        {
            return Health > 0;
        }
    }

    public GameCharacter(string name, int health)
    {
        Name = name;
        Health = health;
    }

    public virtual int Attack()
    {
        return 1;
    }

    public virtual void TakeDamage(int amount)
    {
        if (amount <= 0)
            return;

        Health -= amount;
        if (Health < 0)
            Health = 0;
    }
}
