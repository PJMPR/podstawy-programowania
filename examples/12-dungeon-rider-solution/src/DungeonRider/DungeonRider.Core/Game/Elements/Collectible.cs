using DungeonRider.Core.Game.Interfaces;

namespace DungeonRider.Core.Game.Elements
{
    public abstract class Collectible : MapElement, IInteractable
    {
        protected Collectible(int x, int y, char symbol)
            : base(x, y, symbol)
        {
        }

        public string Interact(Player player)
        {
            string message = Collect(player);
            Deactivate();
            return message;
        }

        protected abstract string Collect(Player player);
    }
}
