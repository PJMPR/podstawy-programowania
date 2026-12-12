namespace HeroArena.Core.Game;

public class Slime : GameCharacter
{
    public int AttackPower { get; }

    public Slime(string name, int health, int attackPower) : base(name, health)
    {
        AttackPower = attackPower;
    }

    public override int Attack()
    {
        return AttackPower;
    }
}
