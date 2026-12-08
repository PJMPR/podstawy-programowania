namespace DungeonRider.Core.Game.Elements
{
    public class Key : Collectible
    {
        public Key(int x, int y)
            : base(x, y, 'k')
        {
        }

        protected override string Collect(Player player)
        {
            player.AddKey();
            return "Podnosisz klucz.";
        }
    }
}
