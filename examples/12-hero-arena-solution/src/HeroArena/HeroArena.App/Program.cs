using HeroArena.Core.Game;
using HeroArena.Core.Game.Interfaces;
using HeroArena.Core.Game.Items;

namespace HeroArena.App;

public class Program
{
    public static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("=== Arena Bohaterów ===");

        Hero hero = new Hero("Ada", 45, 6);
        IUsable potion = new HealthPotion(8);
        List<GameCharacter> enemies = CreateEnemies(3);
        int defeatedEnemies = 0;

        foreach (GameCharacter enemy in enemies)
        {
            if (!hero.IsAlive)
                break;

            Battle.Fight(hero, enemy);

            if (enemy.IsAlive)
                break;

            defeatedEnemies++;
            Console.WriteLine(potion.Use(hero));
            Console.WriteLine($"{hero.Name}: {hero.Health}/{hero.MaximumHealth} HP");
            Console.WriteLine();
        }

        Console.WriteLine($"Pokonani przeciwnicy: {defeatedEnemies}/{enemies.Count}");
        Console.WriteLine(hero.IsAlive && defeatedEnemies == enemies.Count
            ? "Bohater wygrywa turniej!"
            : "Bohater przegrywa turniej.");
    }

    private static List<GameCharacter> CreateEnemies(int count)
    {
        List<GameCharacter> enemies = new List<GameCharacter>();

        for (int i = 0; i < count; i++)
        {
            int enemyType = Random.Shared.Next(3);

            if (enemyType == 0)
                enemies.Add(new Slime($"Szlam {i + 1}", 14, 3));
            else if (enemyType == 1)
                enemies.Add(new Skeleton($"Szkielet {i + 1}", 18, 4));
            else
                enemies.Add(new ArmoredOrc($"Ork {i + 1}", 22, 5, 2));
        }

        return enemies;
    }
}
