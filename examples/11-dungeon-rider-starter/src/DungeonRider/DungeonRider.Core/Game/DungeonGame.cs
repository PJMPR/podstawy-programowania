using DungeonRider.Core.Maps;
using DungeonRider.Core.Game.Elements;
using System;
using System.Collections.Generic;

namespace DungeonRider.Core.Game
{
    public class DungeonGame
    {
        public DungeonMap Map { get; private set; }
        public Player Player { get; private set; }
        public List<Gold> GoldItems { get; private set; }
        public List<Weapon> Weapons { get; private set; }
        public List<TreasureChest> Chests { get; private set; }
        public List<Enemy> Enemies { get; private set; }
        public string LastMessage { get; private set; }

        public DungeonGame(DungeonMap map, Player player)
        {
            Map = map;
            Player = player;
            GoldItems = new List<Gold>();
            Weapons = new List<Weapon>();
            Chests = new List<TreasureChest>();
            Enemies = new List<Enemy>();
            LastMessage = "Znajdź skarby i dotrzyj do wyjścia.";
        }

        public static DungeonGame CreateSample()
        {
            DungeonMap map = new DungeonMap(12, 7);
            map.SetField(10, 1, '>');
            map.SetField(4, 3, '#');
            map.SetField(5, 3, '#');

            Player player = new Player("Ada", 2, 2);
            DungeonGame game = new DungeonGame(map, player);
            game.GoldItems.Add(new Gold(3, 2, 8));
            game.Weapons.Add(new Weapon(6, 2, 3));
            game.Chests.Add(new TreasureChest(8, 4, 15));
            game.Enemies.Add(new Enemy(3, 5, 10, 3));
            return game;
        }

        public bool TryMovePlayer(int dx, int dy)
        {
            int nextX = Player.X + dx;
            int nextY = Player.Y + dy;

            if (!Map.IsWalkable(nextX, nextY))
            {
                LastMessage = "Ruch zablokowany.";
                return false;
            }

            Player.MoveTo(nextX, nextY);
            HandleInteraction();
            return true;
        }

        private void HandleInteraction()
        {
            int i;

            for (i = 0; i < GoldItems.Count; i++)
            {
                Gold gold = GoldItems[i];
                if (!gold.Collected && gold.X == Player.X && gold.Y == Player.Y)
                {
                    Player.AddGold(gold.Amount);
                    gold.Collect();
                    LastMessage = "Podnosisz " + gold.Amount + " sztuk złota.";
                    return;
                }
            }

            for (i = 0; i < Weapons.Count; i++)
            {
                Weapon weapon = Weapons[i];
                if (!weapon.Collected && weapon.X == Player.X && weapon.Y == Player.Y)
                {
                    Player.EquipWeapon(weapon.AttackBonus);
                    weapon.Collect();
                    LastMessage = "Znajdujesz broń. Atak rośnie o " + weapon.AttackBonus + ".";
                    return;
                }
            }

            for (i = 0; i < Chests.Count; i++)
            {
                TreasureChest chest = Chests[i];
                if (!chest.Opened && chest.X == Player.X && chest.Y == Player.Y)
                {
                    Player.AddGold(chest.GoldAmount);
                    chest.Open();
                    LastMessage = "Otwierasz skrzynię i znajdujesz " + chest.GoldAmount + " złota.";
                    return;
                }
            }

            for (i = 0; i < Enemies.Count; i++)
            {
                Enemy enemy = Enemies[i];
                if (enemy.IsAlive && enemy.X == Player.X && enemy.Y == Player.Y)
                {
                    enemy.TakeDamage(Player.AttackPower);
                    if (enemy.IsAlive)
                    {
                        Player.TakeDamage(enemy.Damage);
                        LastMessage = "Wymiana ciosów z przeciwnikiem.";
                    }
                    else
                    {
                        LastMessage = "Pokonujesz przeciwnika.";
                    }
                    return;
                }
            }

            if (Map.GetField(Player.X, Player.Y) == '>')
            {
                LastMessage = "Docierasz do wyjścia.";
            }
            else
            {
                LastMessage = "Idziesz dalej.";
            }
        }

        public bool IsFinished()
        {
            return Player.Health == 0 || Map.GetField(Player.X, Player.Y) == '>';
        }
    }
}


