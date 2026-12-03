namespace DungeonRider.Core.Game.Elements
{
    public class Gold
    {
        public int X { get; private set; }
        public int Y { get; private set; }
        public char Symbol { get; private set; }
        public int Amount { get; private set; }
        public bool Collected { get; private set; }

        public Gold(int x, int y, int amount)
        {
            X = x;
            Y = y;
            Symbol = '$';
            Amount = amount;
            Collected = false;
        }

        public void Collect()
        {
            Collected = true;
        }
    }
}
