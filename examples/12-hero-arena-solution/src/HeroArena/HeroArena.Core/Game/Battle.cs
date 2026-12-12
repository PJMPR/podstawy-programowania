namespace HeroArena.Core.Game;

public static class Battle
{
    public static void Fight(GameCharacter first, GameCharacter second)
    {
        Console.WriteLine($"Walka: {first.Name} kontra {second.Name}");

        while (first.IsAlive && second.IsAlive)
        {
            PerformTurn(first, second);

            if (second.IsAlive)
                PerformTurn(second, first);
        }

        GameCharacter winner = first.IsAlive ? first : second;
        Console.WriteLine($"Zwycięzca: {winner.Name}");
        Console.WriteLine();
    }

    private static void PerformTurn(GameCharacter attacker, GameCharacter target)
    {
        int healthBefore = target.Health;
        int attackPower = attacker.Attack();
        target.TakeDamage(attackPower);
        int actualDamage = healthBefore - target.Health;

        Console.WriteLine(
            $"{attacker.Name} atakuje z siłą {attackPower} i zadaje {actualDamage}. " +
            $"{target.Name}: {target.Health} HP");
    }
}
