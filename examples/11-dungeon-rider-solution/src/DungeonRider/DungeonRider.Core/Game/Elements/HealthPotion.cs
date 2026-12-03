using DungeonRider.Core.Game.Interfaces;
using System;

namespace DungeonRider.Core.Game.Elements
{
    public class HealthPotion : IMapElement, IInteractable
    {
        public int X { get; private set; }
        public int Y { get; private set; }
        public char Symbol { get; private set; }
        public bool IsActive { get; private set; }

        public HealthPotion(int x, int y)
        {
            X = x;
            Y = y;
            Symbol = '!';
            IsActive = true;
        }

        public string Interact(Player player, Random random)
        {
            int amount = random.Next(5, 13);
            int healthBefore = player.Health;
            player.Heal(amount);
            int healed = player.Health - healthBefore;
            IsActive = false;
            return "Wypijasz miksturę i odzyskujesz " + healed + " punktów zdrowia.";
        }
    }
}
