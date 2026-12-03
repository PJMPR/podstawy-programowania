using System;

namespace DungeonRider.Core.Game.Interfaces
{
    public interface IInteractable
    {
        string Interact(Player player, Random random);
    }
}
