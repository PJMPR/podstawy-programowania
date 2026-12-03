using DungeonRider.Core.Game.Interfaces;
using System;

namespace DungeonRider.Core.Game.Elements
{
    public class Key : IMapElement, IInteractable
    {
        public int X { get; private set; }
        public int Y { get; private set; }
        public char Symbol { get; private set; }
        public bool IsActive { get; private set; }

        public Key(int x, int y)
        {
            X = x;
            Y = y;
            Symbol = 'k';
            IsActive = true;
        }

        public string Interact(Player player, Random random)
        {
            player.AddKey();
            IsActive = false;
            return "Podnosisz klucz.";
        }
    }
}
