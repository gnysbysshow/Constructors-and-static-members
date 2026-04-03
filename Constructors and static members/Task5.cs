using System;
using System.Collections.Generic;


namespace Constructors_and_static_members
{
    internal class Task5
    {
        static void Main()
        {
            List<Player> players = new List<Player>();
            players.Add(new Player("Алексей"));
            players.Add(new Player("Мария"));
            players.Add(new Player("Дмитрий"));
            players.Add(new Player("Елена"));

            Console.WriteLine("Созданные игроки:");
            foreach (var player in players)
            {
                player.PrintInfo();
            }

            Console.WriteLine("\n--- Начисление очков ---");

            Random random = new Random();

            foreach (var player in players)
            {
                Console.WriteLine($"\nИгрок: {player.Name}");
                Console.Write("Выберите способ начисления очков (1 - случайные, 2 - ввести вручную): ");
                int choice = Convert.ToInt32(Console.ReadLine());

                int points = 0;
                if (choice == 1)
                {
                    points = random.Next(1, 101);
                    Console.WriteLine($"Сгенерировано случайное количество очков: {points}");
                }
                else
                {
                    Console.Write("Введите количество очков для начисления: ");
                    points = Convert.ToInt32(Console.ReadLine());
                }

                player.AddPoints(points);
            }

            Player.PrintRecord();

            Console.WriteLine("\n--- Итоговое состояние игроков ---");
            foreach (var player in players)
            {
                player.PrintInfo();
            }
        }
    }
}

public class Player
{
    public string Name;
    public int Score;

    private static int highScore = 0;
    private static string recordHolder = "Нет рекорда";

    public Player(string name)
    {
        Name = name;
        Score = 0;
    }

    public void AddPoints(int points)
    {
        Score += points;
        Console.WriteLine($"Игрок {Name} получил {points} очков. Всего очков: {Score}");
        CheckRecord();
    }

    public void CheckRecord()
    {
        if (Score > highScore)
        {
            highScore = Score;
            recordHolder = Name;
            Console.WriteLine($"*** НОВЫЙ РЕКОРД! ***");
            Console.WriteLine($"Рекордсмен: {recordHolder}, Очки: {highScore}");
        }
    }

    public static void PrintRecord()
    {
        Console.WriteLine($"\n=== МИРОВОЙ РЕКОРД ===");
        Console.WriteLine($"Рекордсмен: {recordHolder}");
        Console.WriteLine($"Рекорд: {highScore} очков");
    }

    public void PrintInfo()
    {
        Console.WriteLine($"Игрок: {Name}, Очки: {Score}");
    }
}
