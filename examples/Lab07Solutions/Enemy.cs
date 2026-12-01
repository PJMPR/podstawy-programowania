public class Enemy
{
    public string Name { get; set; }
    public int Health { get; set; }
    public int Damage { get; set; }
    public int GoldReward { get; set; }
    public string AttackType { get; set; }
    public int DefenseChance { get; set; }
    public int EscapeChance { get; set; }
    public bool IsDefending { get; set; }
    public bool HasEscaped { get; set; }

    public Enemy(string name, int health, int damage, int goldReward)
    {
        Name = name;
        Health = health;
        Damage = damage;
        GoldReward = goldReward;
        AttackType = "zwykły atak";
        DefenseChance = 0;
        EscapeChance = 0;
        IsDefending = false;
        HasEscaped = false;
    }

    public bool TakeDamage(int damage)
    {
        if (damage <= 0 || !IsAlive() || HasEscaped)
        {
            return false;
        }

        int finalDamage = damage;

        if (IsDefending)
        {
            finalDamage = damage / 2;
            IsDefending = false;
        }

        Health -= finalDamage;

        if (Health < 0)
        {
            Health = 0;
        }

        return true;
    }

    public bool IsAlive()
    {
        return Health > 0 && !HasEscaped;
    }

    public string ChooseAction(Random random)
    {
        if (!IsAlive())
        {
            return "brak akcji";
        }

        int roll = random.Next(1, 101);

        if (Health <= 15 && roll <= EscapeChance)
        {
            HasEscaped = true;
            return "ucieczka";
        }

        if (roll <= EscapeChance + DefenseChance)
        {
            IsDefending = true;
            return "obrona";
        }

        return "atak";
    }
}
