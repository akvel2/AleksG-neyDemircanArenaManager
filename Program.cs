using System;

namespace ArenaManager
{
    class Program
    {
        static void Main(string[] args)
        {
            Hero[] heroes = new Hero[5];
            heroes[0] = new Hero("Jerusalem", 100, 15);
            heroes[1] = new Hero("Boris", 100, 12);
            heroes[2] = new Hero("Akvel", 120, 20);
            heroes[3] = new Hero("The Lake Knight", 90, 18);
            heroes[4] = new Hero("Andor", 110, 14);

            bool running = true;

            while (running)
            {
                Console.WriteLine("\n1) List 2) Duel 3) Heal 4) Champion 0) Exit");
                Console.Write("> ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        ListHeroes(heroes);
                        break;
                    case "2":
                        Duel(heroes);
                        break;
                    case "3":
                        HealAll(heroes);
                        break;
                    case "4":
                        FindChampion(heroes);
                        break;
                    case "0":
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Try again.");
                        break;
                }
            }
        }

        static void ListHeroes(Hero[] heroes)
        {
            for (int i = 0; i < heroes.Length; i++)
            {
                Console.Write($"[{i}] ");
                heroes[i].ShowInfo();
            }
        }

        static void Duel(Hero[] heroes)
        {
            Console.Write("Hero 1 (0-4)? ");
            if (!int.TryParse(Console.ReadLine(), out int chosenHero1) || chosenHero1 < 0 || chosenHero1 >= heroes.Length)
            {
                Console.WriteLine("Invalid hero index.");
                return;
            }

            Console.Write("Hero 2 (0-4)? ");
            if (!int.TryParse(Console.ReadLine(), out int chosenHero2) || chosenHero2 < 0 || chosenHero2 >= heroes.Length)
            {
                Console.WriteLine("Invalid hero index.");
                return;
            }

            if (chosenHero1 == chosenHero2)
            {
                Console.WriteLine("One cannot duel themselves!");
                return;
            }

            Hero hero1 = heroes[chosenHero1];
            Hero hero2 = heroes[chosenHero2];

            hero1.Hp = 100;
            hero2.Hp = 100;

            Console.WriteLine($"--- {hero1.Name} vs {hero2.Name} ---");

            while (hero1.IsAlive() && hero2.IsAlive())
            {
                hero1.Attack(hero2);
                if (!hero2.IsAlive())
                    break;

                hero2.Attack(hero1);
            }

            if (hero1.IsAlive())
            {
                Console.WriteLine($"{hero1.Name} wins!");
                hero1.Wins++;
            }
            else
            {
                Console.WriteLine($"{hero2.Name} wins!");
                hero2.Wins++;
            }
        }

        static void HealAll(Hero[] heroes)
        {
            foreach (Hero h in heroes)
            {
                h.Heal();
            }
        }

        static void FindChampion(Hero[] heroes)
        {
            Hero champion = heroes[0];

            for (int i = 1; i < heroes.Length; i++)
            {
                if (heroes[i].Wins > champion.Wins)
                {
                    champion = heroes[i];
                }
            }

            Console.WriteLine($"The current champion is {champion.Name} with {champion.Wins} wins!");
        }
    }
}