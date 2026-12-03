using DungeonRider.Core.Game.Interfaces;
using System;

namespace DungeonRider.Core.Game
{
    public class Player : IAttacker, IDamageable
    {
        public string Name { get; private set; }
        public int X { get; private set; }
        public int Y { get; private set; }
        public int MovesCount { get; private set; }
        public int Health { get; private set; }
        public int MaximumHealth { get; private set; }
        public int Gold { get; private set; }
        public int AttackPower { get; private set; }
        public int Keys { get; private set; }

        public bool IsAlive
        {
            get
            {
                return Health > 0;
            }
        }

        public Player(string name, int x, int y)
        {
            Name = name;
            X = x;
            Y = y;
            MovesCount = 0;
            MaximumHealth = 40;
            Health = MaximumHealth;
            Gold = 0;
            AttackPower = 4;
            Keys = 0;
        }

        public void MoveTo(int x, int y)
        {
            X = x;
            Y = y;
            MovesCount++;
        }

        public int Attack(Random random)
        {
            return AttackPower + random.Next(0, 4);
        }

        public void TakeDamage(int damage)
        {
            Health = Health - damage;
            if (Health < 0)
            {
                Health = 0;
            }
        }

        public void Heal(int amount)
        {
            Health = Health + amount;
            if (Health > MaximumHealth)
            {
                Health = MaximumHealth;
            }
        }

        public void AddGold(int amount)
        {
            Gold = Gold + amount;
        }

        public void EquipWeapon(int attackBonus)
        {
            AttackPower = AttackPower + attackBonus;
        }

        public void AddKey()
        {
            Keys++;
        }

        public bool UseKey()
        {
            if (Keys == 0)
            {
                return false;
            }

            Keys--;
            return true;
        }
    }
}
