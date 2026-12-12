using HeroArena.Core.Game.Interfaces;

namespace HeroArena.Core.Game.Items;

public class HealthPotion : IUsable
{
    public int HealingPower { get; }
    public bool IsUsed { get; private set; }

    public HealthPotion(int healingPower)
    {
        HealingPower = healingPower;
    }

    public string Use(Hero hero)
    {
        if (IsUsed)
            return "Mikstura została już zużyta.";

        int healthBefore = hero.Health;
        hero.Heal(HealingPower);
        int healed = hero.Health - healthBefore;
        IsUsed = true;
        return $"Mikstura przywraca {healed} HP.";
    }
}
