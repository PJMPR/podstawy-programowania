using System;

namespace DungeonRider.Core.Game.Elements
{
    public class HealthPotion : Collectible
    {
        public HealthPotion(int x, int y)
            : base(x, y, '!')
        {
        }

        protected override string Collect(Player player)
        {
            int amount = Random.Shared.Next(5, 13);
            int healthBefore = player.Health;
            player.Heal(amount);
            int healed = player.Health - healthBefore;
            return "Wypijasz miksturę i odzyskujesz " + healed + " punktów zdrowia.";
        }
    }
}
