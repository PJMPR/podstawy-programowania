using HeroArena.Core.Game.Interfaces;

namespace HeroArena.Core.Game;

public static class Battle
{
    public static void Fight(Hero hero, Slime slime)
    {
        Console.WriteLine($"Walka: {hero.Name} kontra {slime.Name}");

        while (hero.IsAlive && slime.IsAlive)
        {
            int heroDamage = DealDamage(hero, slime);
            Console.WriteLine($"{hero.Name} zadaje {heroDamage}. {slime.Name}: {slime.Health} HP");

            if (!slime.IsAlive)
                break;

            int slimeDamage = DealDamage(slime, hero);
            Console.WriteLine($"{slime.Name} zadaje {slimeDamage}. {hero.Name}: {hero.Health} HP");
        }

        string winner = hero.IsAlive ? hero.Name : slime.Name;
        Console.WriteLine($"Zwycięzca: {winner}");
    }

    private static int DealDamage(IAttacker attacker, IDamageable target)
    {
        int damage = attacker.Attack();
        target.TakeDamage(damage);
        return damage;
    }
}
