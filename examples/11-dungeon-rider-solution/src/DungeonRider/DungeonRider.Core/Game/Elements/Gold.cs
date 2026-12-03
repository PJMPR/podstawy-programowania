using DungeonRider.Core.Game.Interfaces;
using System;

namespace DungeonRider.Core.Game.Elements
{
    public class Gold : IMapElement, IInteractable
    {
        public int X { get; private set; }
        public int Y { get; private set; }
        public char Symbol { get; private set; }
        public bool IsActive { get; private set; }
        private int minimumAmount;
        private int maximumAmount;

        public Gold(int x, int y, int minimumAmount, int maximumAmount)
        {
            X = x;
            Y = y;
            Symbol = '$';
            IsActive = true;
            this.minimumAmount = minimumAmount;
            this.maximumAmount = maximumAmount;
        }

        public string Interact(Player player, Random random)
        {
            int amount = random.Next(minimumAmount, maximumAmount + 1);
            player.AddGold(amount);
            IsActive = false;
            return "Podnosisz " + amount + " sztuk złota.";
        }
    }
}
