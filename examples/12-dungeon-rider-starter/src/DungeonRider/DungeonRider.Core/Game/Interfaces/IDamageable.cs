namespace DungeonRider.Core.Game.Interfaces
{
    public interface IDamageable
    {
        int Health { get; }
        bool IsAlive { get; }
        void TakeDamage(int damage);
    }
}
