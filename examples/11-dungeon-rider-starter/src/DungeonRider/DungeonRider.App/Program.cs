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

            while (!game.IsFinished)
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
                    bool playerMoved = game.Player.TryMove(dx, dy, game.Map);

                    if (!playerMoved)
                    {
                        message = "Ruch zablokowany.";
                    }
                    else if (game.IsAtExit && !game.IsFinished)
                    {
                        message = "Wyjście jest zamknięte. Pozostałe skarby: " +
                                  game.RemainingTreasures + ".";
                    }
                }
            }

            Console.Clear();
            MapRenderer.Print(game);

            if (game.IsFinished)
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


