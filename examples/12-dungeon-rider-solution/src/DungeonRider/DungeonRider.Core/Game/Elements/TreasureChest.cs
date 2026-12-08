using System;

namespace DungeonRider.Core.Game.Elements
{
    public class TreasureChest : Collectible
    {
        private int minimumGold;
        private int maximumGold;

        public TreasureChest(int x, int y, int minimumGold, int maximumGold)
            : base(x, y, 'C')
        {
            this.minimumGold = minimumGold;
            this.maximumGold = maximumGold;
        }

        protected override string Collect(Player player)
        {
            int amount = Random.Shared.Next(minimumGold, maximumGold + 1);
            player.AddGold(amount);
            return "Otwierasz skrzynię i znajdujesz " + amount + " złota.";
        }
    }
}
