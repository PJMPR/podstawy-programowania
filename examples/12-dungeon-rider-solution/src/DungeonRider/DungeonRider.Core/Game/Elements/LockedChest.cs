using DungeonRider.Core.Game.Interfaces;
using System;

namespace DungeonRider.Core.Game.Elements
{
    public class LockedChest : MapElement, IInteractable, IBlockingElement
    {
        public bool IsBlocking
        {
            get
            {
                return IsActive;
            }
        }

        public LockedChest(int x, int y)
            : base(x, y, 'L')
        {
        }

        public string Interact(Player player)
        {
            if (!player.UseKey())
            {
                return "Skrzynia jest zamknięta. Potrzebujesz klucza.";
            }

            int amount = Random.Shared.Next(20, 41);
            player.AddGold(amount);
            Deactivate();
            return "Otwierasz zamkniętą skrzynię i znajdujesz " + amount + " złota.";
        }
    }
}
