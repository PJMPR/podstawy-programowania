using System;

namespace DungeonRider.Core.Game.Elements
{
    public class Gold : Collectible
    {
        private int minimumAmount;
        private int maximumAmount;

        public Gold(int x, int y, int minimumAmount, int maximumAmount)
            : base(x, y, '$')
        {
            this.minimumAmount = minimumAmount;
            this.maximumAmount = maximumAmount;
        }

        protected override string Collect(Player player)
        {
            int amount = Random.Shared.Next(minimumAmount, maximumAmount + 1);
            player.AddGold(amount);
            return "Podnosisz " + amount + " sztuk złota.";
        }
    }
}
