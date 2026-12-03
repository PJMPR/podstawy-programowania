using DungeonRider.Core.Game.Interfaces;
using System;

namespace DungeonRider.Core.Game.Elements
{
    public class Weapon : IMapElement, IInteractable
    {
        public int X { get; private set; }
        public int Y { get; private set; }
        public char Symbol { get; private set; }
        public bool IsActive { get; private set; }
        public int AttackBonus { get; private set; }

        public Weapon(int x, int y, int attackBonus)
        {
            X = x;
            Y = y;
            Symbol = ')';
            IsActive = true;
            AttackBonus = attackBonus;
        }

        public string Interact(Player player, Random random)
        {
            player.EquipWeapon(AttackBonus);
            IsActive = false;
            return "Znajdujesz broń. Atak rośnie o " + AttackBonus + ".";
        }
    }
}
