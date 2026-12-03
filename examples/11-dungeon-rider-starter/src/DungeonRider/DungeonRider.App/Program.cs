using DungeonRider.App.UI;
using DungeonRider.Core.Game;
using System;

namespace DungeonRider.App
{
    public class Program
    {
        public static void Main()
        {
            DungeonGame game = DungeonGame.CreateSample();
            string message = "";

            while (!game.IsFinished())
            {
                Console.Clear();
                MapRenderer.Print(game);

                if (message != "")
                {
                    Console.WriteLine(message);
                    message = "";
                }

                Console.Write("Ruch (WASD, Q — koniec): ");
                ConsoleKey key = Console.ReadKey(true).Key;

                if (key == ConsoleKey.Q)
                {
                    break;
                }

                int dx = 0;
                int dy = 0;

                switch (key)
                {
                    case ConsoleKey.W:
                        dy = -1;
                        break;
                    case ConsoleKey.S:
                        dy = 1;
                        break;
                    case ConsoleKey.A:
                        dx = -1;
                        break;
                    case ConsoleKey.D:
                        dx = 1;
                        break;
                }

                if (dx != 0 || dy != 0)
                {
                    game.TryMovePlayer(dx, dy);
                    message = game.LastMessage;
                }
            }

            Console.Clear();
            MapRenderer.Print(game);

            if (game.Player.Health == 0)
            {
                Console.WriteLine("Gracz został pokonany.");
            }
            else if (game.IsFinished())
            {
                Console.WriteLine("Dotarłeś do wyjścia!");
            }
            else
            {
                Console.WriteLine("Koniec gry.");
            }
        }
    }
}


