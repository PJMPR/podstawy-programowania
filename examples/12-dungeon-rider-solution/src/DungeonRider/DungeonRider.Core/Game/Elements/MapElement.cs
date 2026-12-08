using DungeonRider.Core.Game.Interfaces;

namespace DungeonRider.Core.Game.Elements
{
    public abstract class MapElement : IMapElement
    {
        public int X { get; private set; }
        public int Y { get; private set; }
        public char Symbol { get; protected set; }
        public bool IsActive { get; protected set; }

        protected MapElement(int x, int y, char symbol)
        {
            X = x;
            Y = y;
            Symbol = symbol;
            IsActive = true;
        }

        protected void Deactivate()
        {
            IsActive = false;
        }
    }
}
