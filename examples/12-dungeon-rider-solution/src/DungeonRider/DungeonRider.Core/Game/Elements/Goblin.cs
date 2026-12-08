namespace DungeonRider.Core.Game.Elements
{
    public class Goblin : Enemy
    {
        protected override string Name { get { return "goblin"; } }

        public Goblin(int x, int y)
            : base(x, y, 'G', 16, 2, 5, 4, 10)
        {
        }
    }
}
