using DungeonRider.Core.Game.Interfaces;
using System;

namespace DungeonRider.Core.Game.Elements
{
    public abstract class Enemy : MapElement, IInteractable, IBlockingElement, IAttacker, IDamageable
    {
        public int Health { get; private set; }
        public bool IsAlive { get { return Health > 0; } }
        public bool IsBlocking { get { return IsAlive; } }
        public int MinimumDamage { get; private set; }
        public int MaximumDamage { get; private set; }
        public int MinimumReward { get; private set; }
        public int MaximumReward { get; private set; }

        protected Enemy(int x, int y, char symbol, int health, int minimumDamage,
            int maximumDamage, int minimumReward, int maximumReward)
            : base(x, y, symbol)
        {
            Health = health;
            MinimumDamage = minimumDamage;
            MaximumDamage = maximumDamage;
            MinimumReward = minimumReward;
            MaximumReward = maximumReward;
        }

        public int Attack()
        {
            return Random.Shared.Next(MinimumDamage, MaximumDamage + 1);
        }

        public void TakeDamage(int damage)
        {
            Health = Math.Max(0, Health - damage);
            if (!IsAlive)
            {
                Deactivate();
            }
        }

        public string Interact(Player player)
        {
            int damageToPlayer = 0;
            int damageToEnemy = 0;

            while (IsAlive && player.IsAlive)
            {
                int damage = player.Attack();
                TakeDamage(damage);
                damageToEnemy += damage;

                if (IsAlive)
                {
                    damage = Attack();
                    player.TakeDamage(damage);
                    damageToPlayer += damage;
                }
            }

            if (!player.IsAlive)
            {
                return Name + " zadaje łącznie " + damageToPlayer +
                       " obrażeń. Gracz zostaje pokonany.";
            }

            int reward = Random.Shared.Next(MinimumReward, MaximumReward + 1);
            player.AddGold(reward);
            return "Pokonujesz: " + Name + ", zadając " + damageToEnemy +
                   " obrażeń. Zdobywasz " + reward + " złota.";
        }

        protected abstract string Name { get; }
    }
}
