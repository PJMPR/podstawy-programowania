using DungeonRider.Core.Game.Interfaces;
using System;

namespace DungeonRider.Core.Game.Elements
{
    public class Skeleton : IMapElement, IInteractable, IBlockingElement, IAttacker, IDamageable
    {
        public int X { get; private set; }
        public int Y { get; private set; }
        public char Symbol { get; private set; }
        public bool IsActive { get { return IsAlive; } }
        public int Health { get; private set; }
        public bool IsAlive { get { return Health > 0; } }
        public bool IsBlocking { get { return IsAlive; } }

        public Skeleton(int x, int y)
        {
            X = x;
            Y = y;
            Symbol = 'S';
            Health = 22;
        }

        public int Attack(Random random)
        {
            return random.Next(3, 8);
        }

        public void TakeDamage(int damage)
        {
            Health = Health - damage;
            if (Health < 0)
            {
                Health = 0;
            }
        }

        public string Interact(Player player, Random random)
        {
            int playerDamage = 0;
            int enemyDamage = 0;

            while (IsAlive && player.IsAlive)
            {
                int damage = player.Attack(random);
                TakeDamage(damage);
                enemyDamage = enemyDamage + damage;

                if (IsAlive)
                {
                    damage = Attack(random);
                    player.TakeDamage(damage);
                    playerDamage = playerDamage + damage;
                }
            }

            if (!player.IsAlive)
            {
                return "Szkielet zadał łącznie " + playerDamage + " obrażeń. Gracz został pokonany.";
            }

            int reward = random.Next(8, 17);
            player.AddGold(reward);
            return "Pokonujesz szkieleta, zadając " + enemyDamage + " obrażeń. Zdobywasz " + reward + " złota.";
        }
    }
}
