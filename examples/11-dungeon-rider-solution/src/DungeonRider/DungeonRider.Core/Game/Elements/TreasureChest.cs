using DungeonRider.Core.Game.Interfaces;
using System;

namespace DungeonRider.Core.Game.Elements
{
    public class TreasureChest : IMapElement, IInteractable
    {
        public int X { get; private set; }
        public int Y { get; private set; }
        public char Symbol { get; private set; }
        public bool IsActive { get; private set; }
        private int minimumGold;
        private int maximumGold;

        public TreasureChest(int x, int y, int minimumGold, int maximumGold)
        {
            X = x;
            Y = y;
            Symbol = 'C';
            IsActive = true;
            this.minimumGold = minimumGold;
            this.maximumGold = maximumGold;
        }

        public string Interact(Player player, Random random)
        {
            int amount = random.Next(minimumGold, maximumGold + 1);
            player.AddGold(amount);
            IsActive = false;
            return "Otwierasz skrzynię i znajdujesz " + amount + " złota.";
        }
    }
}
