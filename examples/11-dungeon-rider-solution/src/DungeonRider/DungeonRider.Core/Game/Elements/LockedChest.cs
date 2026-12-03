using DungeonRider.Core.Game.Interfaces;
using System;

namespace DungeonRider.Core.Game.Elements
{
    public class LockedChest : IMapElement, IInteractable, IBlockingElement
    {
        public int X { get; private set; }
        public int Y { get; private set; }
        public char Symbol { get; private set; }
        public bool IsActive { get; private set; }

        public bool IsBlocking
        {
            get
            {
                return IsActive;
            }
        }

        public LockedChest(int x, int y)
        {
            X = x;
            Y = y;
            Symbol = 'L';
            IsActive = true;
        }

        public string Interact(Player player, Random random)
        {
            if (!player.UseKey())
            {
                return "Skrzynia jest zamknięta. Potrzebujesz klucza.";
            }

            int amount = random.Next(20, 41);
            player.AddGold(amount);
            IsActive = false;
            return "Otwierasz zamkniętą skrzynię i znajdujesz " + amount + " złota.";
        }
    }
}
