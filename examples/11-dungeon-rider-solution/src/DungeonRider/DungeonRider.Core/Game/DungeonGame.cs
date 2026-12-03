using DungeonRider.Core.Game.Elements;
using DungeonRider.Core.Game.Interfaces;
using DungeonRider.Core.Maps;
using System;
using System.Collections.Generic;

namespace DungeonRider.Core.Game
{
    public class DungeonGame
    {
        private readonly Random random;

        public DungeonMap Map { get; private set; }
        public Player Player { get; private set; }
        public List<IMapElement> Elements { get; private set; }
        public string LastMessage { get; private set; }

        public DungeonGame(DungeonMap map, Player player, Random random)
        {
            Map = map;
            Player = player;
            this.random = random;
            Elements = new List<IMapElement>();
            LastMessage = "Znajdź skarby i dotrzyj do wyjścia.";
        }

        public static DungeonGame CreateSample()
        {
            Random random = new Random();
            DungeonMap map = new DungeonMap(14, 8);
            map.SetField(12, 6, '>');
            map.SetField(5, 3, '#');
            map.SetField(6, 3, '#');
            map.SetField(7, 3, '#');

            Player player = new Player("Ada", 2, 2);
            DungeonGame game = new DungeonGame(map, player, random);
            game.AddRandomElements();
            return game;
        }

        private void AddRandomElements()
        {
            Position position = FindFreePosition();
            Elements.Add(new Gold(position.X, position.Y, 5, 15));

            position = FindFreePosition();
            Elements.Add(new Weapon(position.X, position.Y, 3));

            position = FindFreePosition();
            Elements.Add(new TreasureChest(position.X, position.Y, 10, 30));

            position = FindFreePosition();
            Elements.Add(new HealthPotion(position.X, position.Y));

            position = FindFreePosition();
            Elements.Add(new Key(position.X, position.Y));

            position = FindFreePosition();
            Elements.Add(new LockedChest(position.X, position.Y));

            position = FindFreePosition();
            Elements.Add(new Goblin(position.X, position.Y));

            position = FindFreePosition();
            Elements.Add(new Skeleton(position.X, position.Y));

            position = FindFreePosition();
            Elements.Add(new Gold(position.X, position.Y, 5, 15));
        }

        private Position FindFreePosition()
        {
            while (true)
            {
                int x = random.Next(1, Map.Width - 1);
                int y = random.Next(1, Map.Height - 1);

                if (Map.IsWalkable(x, y) &&
                    Map.GetField(x, y) != '>' &&
                    !(Player.X == x && Player.Y == y) &&
                    !IsOccupied(x, y))
                {
                    return new Position(x, y);
                }
            }
        }

        private bool IsOccupied(int x, int y)
        {
            for (int i = 0; i < Elements.Count; i++)
            {
                IMapElement element = Elements[i];
                if (element.IsActive && element.X == x && element.Y == y)
                {
                    return true;
                }
            }
            return false;
        }

        public IMapElement GetElementAt(int x, int y)
        {
            for (int i = 0; i < Elements.Count; i++)
            {
                IMapElement element = Elements[i];
                if (element.IsActive && element.X == x && element.Y == y)
                {
                    return element;
                }
            }
            return null;
        }

        public bool TryMovePlayer(int dx, int dy)
        {
            int nextX = Player.X + dx;
            int nextY = Player.Y + dy;

            if (!Map.IsWalkable(nextX, nextY))
            {
                LastMessage = "Ruch zablokowany przez ścianę.";
                return false;
            }

            IMapElement element = GetElementAt(nextX, nextY);
            IBlockingElement blockingElement = element as IBlockingElement;

            if (blockingElement != null && blockingElement.IsBlocking)
            {
                InteractWith(element);

                if (!Player.IsAlive || blockingElement.IsBlocking)
                {
                    return false;
                }
            }

            Player.MoveTo(nextX, nextY);

            if (element != null && element.IsActive)
            {
                InteractWith(element);
            }
            else if (Map.GetField(nextX, nextY) == '>')
            {
                LastMessage = "Docierasz do wyjścia.";
            }
            else if (blockingElement == null)
            {
                LastMessage = "Idziesz dalej.";
            }

            return true;
        }

        private void InteractWith(IMapElement element)
        {
            IInteractable interactable = element as IInteractable;
            if (interactable != null)
            {
                LastMessage = interactable.Interact(Player, random);
            }
        }

        public bool IsFinished()
        {
            return !Player.IsAlive || Map.GetField(Player.X, Player.Y) == '>';
        }
    }
}
