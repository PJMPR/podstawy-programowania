namespace HeroArena.Core.Game;

public class Skeleton : GameCharacter
{
    public int AttackPower { get; }

    public Skeleton(string name, int health, int attackPower) : base(name, health)
    {
        AttackPower = attackPower;
    }

    public override int Attack()
    {
        return Random.Shared.Next(AttackPower - 1, AttackPower + 2);
    }
}
