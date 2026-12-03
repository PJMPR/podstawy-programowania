namespace DungeonRider.Core.Game.Elements
{
    public class Weapon
    {
        public int X { get; private set; }
        public int Y { get; private set; }
        public char Symbol { get; private set; }
        public int AttackBonus { get; private set; }
        public bool Collected { get; private set; }

        public Weapon(int x, int y, int attackBonus)
        {
            X = x;
            Y = y;
            Symbol = ')';
            AttackBonus = attackBonus;
            Collected = false;
        }

        public void Collect()
        {
            Collected = true;
        }
    }
}
