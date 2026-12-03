using DungeonRider.Core.Game;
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
                        Console.Write(game.Map.GetField(x, y));
                    }
                }

                Console.WriteLine();
            }

            Console.WriteLine("Legenda: # ściana | . podłoga | @ gracz | > wyjście | $ skarb");
            Console.WriteLine("Gracz: " + game.Player.Name + " | Ruchy: " + game.Player.MovesCount);
            Console.WriteLine("Skarby: " + game.Player.CollectedTreasures +
                              " | Pozostało: " + game.RemainingTreasures);
        }
    }
}


