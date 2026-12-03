namespace DungeonRider.Core.Game.Elements
{
    public class Enemy
    {
        public int X { get; private set; }
        public int Y { get; private set; }
        public char Symbol { get; private set; }
        public int Health { get; private set; }
        public int Damage { get; private set; }

        public bool IsAlive
        {
            get
            {
                return Health > 0;
            }
        }

        public Enemy(int x, int y, int health, int damage)
        {
            X = x;
            Y = y;
            Symbol = 'E';
            Health = health;
            Damage = damage;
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
