namespace DungeonRider.Core.Game.Interfaces
{
    public interface IMapElement
    {
        int X { get; }
        int Y { get; }
        char Symbol { get; }
        bool IsActive { get; }
    }
}
