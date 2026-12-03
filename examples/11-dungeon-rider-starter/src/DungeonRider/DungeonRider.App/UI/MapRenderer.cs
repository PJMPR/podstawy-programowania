using DungeonRider.Core.Game;
using DungeonRider.Core.Game.Elements;
using System;

namespace DungeonRider.App.UI
{
    public class MapRenderer
    {
        public static void Print(DungeonGame game)
        {
            for (int y = 0; y < game.Map.Height; y++)
            {
                for (int x = 0; x < game.Map.Width; x++)
                {
                    if (x == game.Player.X && y == game.Player.Y)
                    {
                        Console.Write('@');
                    }
                    else
                    {
                        Console.Write(GetSymbol(game, x, y));
                    }
                }

                Console.WriteLine();
            }

            Console.WriteLine("Legenda: # ściana | . podłoga | @ gracz | > wyjście");
            Console.WriteLine("$ złoto | ) broń | C skrzynia | E przeciwnik");
            Console.WriteLine("Gracz: " + game.Player.Name + " | Ruchy: " + game.Player.MovesCount);
            Console.WriteLine("Zdrowie: " + game.Player.Health + " | Atak: " + game.Player.AttackPower +
                              " | Złoto: " + game.Player.Gold);
        }

        private static char GetSymbol(DungeonGame game, int x, int y)
        {
            int i;

            for (i = 0; i < game.GoldItems.Count; i++)
            {
                Gold gold = game.GoldItems[i];
                if (!gold.Collected && gold.X == x && gold.Y == y)
                {
                    return gold.Symbol;
                }
            }

            for (i = 0; i < game.Weapons.Count; i++)
            {
                Weapon weapon = game.Weapons[i];
                if (!weapon.Collected && weapon.X == x && weapon.Y == y)
                {
                    return weapon.Symbol;
                }
            }

            for (i = 0; i < game.Chests.Count; i++)
            {
                TreasureChest chest = game.Chests[i];
                if (!chest.Opened && chest.X == x && chest.Y == y)
                {
                    return chest.Symbol;
                }
            }

            for (i = 0; i < game.Enemies.Count; i++)
            {
                Enemy enemy = game.Enemies[i];
                if (enemy.IsAlive && enemy.X == x && enemy.Y == y)
                {
                    return enemy.Symbol;
                }
            }

            return game.Map.GetField(x, y);
        }
    }
}


