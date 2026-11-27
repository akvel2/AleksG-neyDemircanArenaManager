namespace ArenaManager
{
    public class Hero
    {
        public string Name;
        public int Hp;
        public int Power;
        public int Wins;

        public Hero(string name, int hp, int power)
        {
            Name = name;
            Hp = hp;
            Power = power;
            Wins = 0;
        }

        public void ShowInfo()
        {
            Console.WriteLine($"{Name} (HP: {Hp}, Power: {Power}, Wins: {Wins})");
        }

        public void TakeDamage(int amount)
        {
            Hp -= amount;
            if (Hp < 0)
            {
                Hp = 0;
            }
        }

        public void Heal()
        {
            Hp += 20;
            Console.WriteLine($"{Name} healed. Current HP: {Hp}");
        }

        public bool IsAlive()
        {
            return Hp > 0;
        }

        public void Attack(Hero target)
        {
            Random rnd = new Random();
            int damage = Power + rnd.Next(-5, 6);
            if (damage < 1) damage = 1;

            target.TakeDamage(damage);
            Console.WriteLine($"{Name} hits {target.Name}: -{damage} (HP left: {target.Hp})");
        }
    }
}