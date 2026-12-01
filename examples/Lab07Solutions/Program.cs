public class Program
{
    public static void Main()
    {
        Console.WriteLine("LABORATORIUM 07 — rozwiązania zadań");
        Console.WriteLine("Wybierz demonstrację od 1 do 9 albo 0, aby zakończyć.");

        while (true)
        {
            Console.Write("\nNumer zadania: ");
            string input = Console.ReadLine() ?? "0";

            if (!int.TryParse(input, out int taskNumber))
            {
                Console.WriteLine("Podaj liczbę od 0 do 9.");
                continue;
            }

            if (taskNumber == 0)
            {
                return;
            }

            switch (taskNumber)
            {
                case 1:
                    Task1();
                    break;
                case 2:
                    Task2();
                    break;
                case 3:
                    Task3();
                    break;
                case 4:
                    Task4();
                    break;
                case 5:
                    Task5();
                    break;
                case 6:
                    Task6();
                    break;
                case 7:
                    Task7();
                    break;
                case 8:
                    Task8();
                    break;
                case 9:
                    Task9();
                    break;
                default:
                    Console.WriteLine("Nie ma takiego zadania.");
                    break;
            }
        }
    }

    public static void PrintPlayer(Player player)
    {
        Console.WriteLine($"{player.Name}: {player.Health}/{player.MaxHealth} HP, poziom {player.Level}, EXP {player.Experience}, złoto {player.Gold}");
    }

    public static void PrintEnemy(Enemy enemy, int number = 0)
    {
        string prefix = number > 0 ? $"{number}. " : "";
        string state = enemy.HasEscaped ? "uciekł" : enemy.IsAlive() ? "żyje" : "pokonany";
        Console.WriteLine($"{prefix}{enemy.Name}: {enemy.Health} HP, atak {enemy.Damage}, stan: {state}");
    }

    public static List<Enemy> CreateEnemies()
    {
        return new List<Enemy>
        {
            new Enemy("Goblin", 30, 8, 10) { AttackType = "sztylet" },
            new Enemy("Nietoperz", 20, 5, 8) { AttackType = "skrzydła", DefenseChance = 15 },
            new Enemy("Ork", 70, 15, 25) { AttackType = "topór", DefenseChance = 10 },
            new Enemy("Mroczny mag", 45, 20, 35) { AttackType = "zaklęcie", EscapeChance = 20 },
            new Enemy("Strażnik lochu", 100, 18, 50) { AttackType = "halabarda", DefenseChance = 20 }
        };
    }

    public static void Task1()
    {
        Console.WriteLine("\nZADANIE 1 — doświadczenie i poziomy");
        Player player = new Player("Maciuś", 100, 25);
        PrintPlayer(player);

        player.AddExperience(50);
        PrintPlayer(player);

        player.AddExperience(50);
        PrintPlayer(player);

        player.AddExperience(250);
        PrintPlayer(player);
    }

    public static void Task2()
    {
        Console.WriteLine("\nZADANIE 2 — bezpieczne obrażenia i leczenie");
        Player player = new Player("Maciuś", 100, 25);
        player.TakeDamage(40);
        PrintPlayer(player);

        Console.WriteLine($"Ujemne obrażenia wykonane: {player.TakeDamage(-10)}");
        Console.WriteLine($"Leczenie wykonane: {player.Heal(500)}");
        PrintPlayer(player);

        player.TakeDamage(500);
        Console.WriteLine($"Leczenie pokonanego gracza wykonane: {player.Heal(20)}");
        PrintPlayer(player);
    }

    public static void Task3()
    {
        Console.WriteLine("\nZADANIE 3 — niezależne obiekty");
        Player macius = new Player("Maciuś", 100, 25);
        Player jan = new Player("Jan", 120, 10);
        Enemy goblin = new Enemy("Goblin", 30, 8, 10);
        Enemy ork = new Enemy("Ork", 70, 15, 25);

        goblin.TakeDamage(10);
        macius.TakeDamage(15);

        PrintPlayer(macius);
        PrintPlayer(jan);
        PrintEnemy(goblin);
        PrintEnemy(ork);
    }

    public static void Task4()
    {
        Console.WriteLine("\nZADANIE 4 — raport listy przeciwników");
        List<Enemy> enemies = CreateEnemies();
        int totalHealth = 0;
        int defeated = 0;
        Enemy strongest = enemies[0];

        enemies[0].TakeDamage(1000);
        enemies[2].TakeDamage(20);

        foreach (Enemy enemy in enemies)
        {
            PrintEnemy(enemy);
            totalHealth += enemy.Health;

            if (!enemy.IsAlive())
            {
                defeated++;
            }

            if (enemy.Health > strongest.Health)
            {
                strongest = enemy;
            }
        }

        Console.WriteLine($"Suma HP: {totalHealth}");
        Console.WriteLine($"Pokonani: {defeated}");
        Console.WriteLine($"Najwięcej HP ma: {strongest.Name}");
    }

    public static int ReadEnemyNumber(List<Enemy> enemies)
    {
        while (true)
        {
            Console.Write("Wybierz numer przeciwnika: ");
            string input = Console.ReadLine() ?? "";

            if (!int.TryParse(input, out int number))
            {
                Console.WriteLine("Numer musi być liczbą.");
                continue;
            }

            if (number < 1 || number > enemies.Count)
            {
                Console.WriteLine("Nie ma przeciwnika o takim numerze.");
                continue;
            }

            if (!enemies[number - 1].IsAlive())
            {
                Console.WriteLine("Ten przeciwnik nie może już walczyć.");
                continue;
            }

            return number - 1;
        }
    }

    public static void Task5()
    {
        Console.WriteLine("\nZADANIE 5 — wybór przeciwnika");
        List<Enemy> enemies = CreateEnemies();

        for (int i = 0; i < enemies.Count; i++)
        {
            PrintEnemy(enemies[i], i + 1);
        }

        int index = ReadEnemyNumber(enemies);
        Console.WriteLine($"Wybrano: {enemies[index].Name}");
    }

    public static void Task6()
    {
        Console.WriteLine("\nZADANIE 6 — pełna tura walki");
        Player player = new Player("Maciuś", 100, 25);
        Enemy enemy = new Enemy("Goblin", 45, 8, 10);
        int round = 1;

        while (player.IsAlive() && enemy.IsAlive())
        {
            Console.WriteLine($"\nTura {round}");
            enemy.TakeDamage(15);
            Console.WriteLine($"Gracz atakuje. {enemy.Name}: {enemy.Health} HP.");

            if (!enemy.IsAlive())
            {
                Console.WriteLine("Przeciwnik został pokonany.");
                player.AddGold(enemy.GoldReward);
                break;
            }

            player.TakeDamage(enemy.Damage);
            Console.WriteLine($"Kontratak. {player.Name}: {player.Health} HP.");
            round++;
        }

        PrintPlayer(player);
    }

    public static void Task7()
    {
        Console.WriteLine("\nZADANIE 7 — przedmioty i leczenie");
        Player player = new Player("Maciuś", 100, 25);
        player.TakeDamage(55);
        player.AddItem(new Item("Mała mikstura", 20, 2));
        player.AddItem(new Item("Duża mikstura", 50, 1));

        PrintPlayer(player);
        player.ShowInventory();
        Console.WriteLine($"Użyto przedmiotu: {player.UseItem(1)}");
        PrintPlayer(player);
        player.ShowInventory();
    }

    public static void Task8()
    {
        Console.WriteLine("\nZADANIE 8 — różne zachowania przeciwników");
        Random random = new Random(7);
        List<Enemy> enemies = CreateEnemies();

        foreach (Enemy enemy in enemies)
        {
            string action = enemy.ChooseAction(random);
            Console.WriteLine($"{enemy.Name}: {action} ({enemy.AttackType})");

            if (action == "obrona")
            {
                enemy.TakeDamage(20);
            }
        }
    }

    public static void Task9()
    {
        Console.WriteLine("\nZADANIE 9 — arena");
        Player player = new Player("Maciuś", 120, 25);
        player.AddItem(new Item("Mikstura", 30, 2));
        List<Enemy> enemies = CreateEnemies();
        Random random = new Random(7);

        while (player.IsAlive() && enemies.Exists(enemy => enemy.IsAlive()))
        {
            Console.WriteLine("\n=== ARENA ===");
            PrintPlayer(player);

            for (int i = 0; i < enemies.Count; i++)
            {
                PrintEnemy(enemies[i], i + 1);
            }

            Console.WriteLine("1 — atak | 2 — użyj przedmiotu | 3 — zakończ");
            Console.Write("Akcja: ");
            string action = Console.ReadLine() ?? "3";

            if (action == "3")
            {
                Console.WriteLine("Koniec areny.");
                return;
            }

            if (action == "2")
            {
                player.ShowInventory();
                Console.Write("Numer przedmiotu: ");
                string itemInput = Console.ReadLine() ?? "";

                if (int.TryParse(itemInput, out int itemNumber) && player.UseItem(itemNumber))
                {
                    Console.WriteLine("Przedmiot został użyty.");
                }
                else
                {
                    Console.WriteLine("Nie udało się użyć przedmiotu.");
                }

                continue;
            }

            if (action != "1")
            {
                Console.WriteLine("Nieznana akcja.");
                continue;
            }

            int enemyIndex = ReadEnemyNumber(enemies);
            Enemy enemy = enemies[enemyIndex];
            enemy.TakeDamage(25);
            Console.WriteLine($"Atakujesz {enemy.Name}.");

            if (!enemy.IsAlive())
            {
                Console.WriteLine($"Pokonano przeciwnika. Otrzymujesz {enemy.GoldReward} złota.");
                player.AddGold(enemy.GoldReward);
                player.AddExperience(100);
                continue;
            }

            string enemyAction = enemy.ChooseAction(random);

            if (enemyAction == "atak")
            {
                player.TakeDamage(enemy.Damage);
                Console.WriteLine($"{enemy.Name} kontratakuje za {enemy.Damage} obrażeń.");
            }
            else if (enemyAction == "obrona")
            {
                Console.WriteLine($"{enemy.Name} przygotowuje obronę.");
            }
            else if (enemyAction == "ucieczka")
            {
                Console.WriteLine($"{enemy.Name} ucieka z areny.");
            }
        }

        Console.WriteLine(player.IsAlive() ? "Zwycięstwo na arenie!" : "Porażka.");
        PrintPlayer(player);
    }
}
