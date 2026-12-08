namespace DungeonRider.Core.Game.Elements
{
    public class Weapon : Collectible
    {
        public int AttackBonus { get; private set; }

        public Weapon(int x, int y, int attackBonus)
            : base(x, y, ')')
        {
            AttackBonus = attackBonus;
        }

        protected override string Collect(Player player)
        {
            player.EquipWeapon(AttackBonus);
            return "Znajdujesz broń. Atak rośnie o " + AttackBonus + ".";
        }
    }
}
