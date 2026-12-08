using DungeonRider.Core.Game;
using DungeonRider.Core.Game.Interfaces;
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
                        IMapElement element = game.GetElementAt(x, y);
                        if (element != null)
                        {
                            Console.Write(element.Symbol);
                        }
                        else
                        {
                            Console.Write(game.Map.GetField(x, y));
                        }
                    }
                }
                Console.WriteLine();
            }

            Console.WriteLine("Legenda: # ściana | . podłoga | @ gracz | > wyjście");
            Console.WriteLine("$ złoto | ) broń | C skrzynia | L zamknięta skrzynia");
            Console.WriteLine("! mikstura | k klucz | G goblin | S szkielet");
            Console.WriteLine("Gracz: " + game.Player.Name + " | Ruchy: " + game.Player.MovesCount);
            Console.WriteLine("Zdrowie: " + game.Player.Health + "/" + game.Player.MaximumHealth +
                              " | Atak: " + game.Player.AttackPower +
                              " | Złoto: " + game.Player.Gold +
                              " | Klucze: " + game.Player.Keys);
        }
    }
}
