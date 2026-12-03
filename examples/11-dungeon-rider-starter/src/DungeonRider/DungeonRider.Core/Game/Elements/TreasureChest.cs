namespace DungeonRider.Core.Game.Elements
{
    public class TreasureChest
    {
        public int X { get; private set; }
        public int Y { get; private set; }
        public char Symbol { get; private set; }
        public int GoldAmount { get; private set; }
        public bool Opened { get; private set; }

        public TreasureChest(int x, int y, int goldAmount)
        {
            X = x;
            Y = y;
            Symbol = 'C';
            GoldAmount = goldAmount;
            Opened = false;
        }

        public void Open()
        {
            Opened = true;
        }
    }
}
