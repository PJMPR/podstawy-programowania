namespace DungeonRider.Core.Game.Elements
{
    public class Skeleton : Enemy
    {
        protected override string Name { get { return "szkielet"; } }

        public Skeleton(int x, int y)
            : base(x, y, 'S', 22, 3, 7, 8, 16)
        {
        }
    }
}
