namespace DungeonRider.Core.Game
{
    public class Player
    {
        public string Name { get; private set; }
        public int X { get; private set; }
        public int Y { get; private set; }
        public int MovesCount { get; private set; }
        public int Health { get; private set; }
        public int Gold { get; private set; }
        public int AttackPower { get; private set; }

        public Player(string name, int x, int y)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                Name = "Gracz";
            }
            else
            {
                Name = name;
            }

            X = x;
            Y = y;
            MovesCount = 0;
            Health = 30;
            Gold = 0;
            AttackPower = 4;
        }

        public void MoveTo(int x, int y)
        {
            X = x;
            Y = y;
            MovesCount++;
        }

        public void AddGold(int amount)
        {
            Gold = Gold + amount;
        }

        public void EquipWeapon(int attackBonus)
        {
            AttackPower = AttackPower + attackBonus;
        }

        public void TakeDamage(int damage)
        {
            Health = Health - damage;

            if (Health < 0)
            {
                Health = 0;
            }
        }
    }
}


