using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NAVAL_BATTLE
{
    internal class Program
    {
        class Ship
        {
            public string Type;
            public int Length;
            public int StartX;
            public int StartY;
            public bool IsHorizontal;
            public int Hits;
            private bool[] hitSegments;

            public Ship(string type, int length, int startX, int startY, bool isHorizontal)
            {
                Type = type;
                Length = length;
                StartX = startX;
                StartY = startY;
                IsHorizontal = isHorizontal;
                Hits = 0;
                hitSegments = new bool[length];
            }

            
            public bool Hit(int segmentIndex)
            {
                if (segmentIndex >= 0 && segmentIndex < Length && !hitSegments[segmentIndex])
                {
                    hitSegments[segmentIndex] = true;
                    Hits++;
                }
                return Hits == Length;
            }

            public int Hit(int x, int y)
            {
                int segmentIndex = -1;
                if (IsHorizontal)
                {
                    if (y == StartY && x >= StartX && x < StartX + Length)
                        segmentIndex = x - StartX;
                }
                else
                {
                    if (x == StartX && y >= StartY && y < StartY + Length)
                        segmentIndex = y - StartY;
                }

                if (segmentIndex != -1 && !hitSegments[segmentIndex])
                {
                    hitSegments[segmentIndex] = true;
                    Hits++;
                }
                return Hits == Length ? 2 : (segmentIndex != -1 && hitSegments[segmentIndex] ? 1 : 0);
            }

            public string GetShipType() => Type;

            
            public void DisplayStatus()
            {
                string status = Hits == Length ? "УБИТ" :
                               Hits > 0 ? $"повреждено {Hits}/{Length}" : "цел";
                Console.WriteLine($"[{Type}] {status} | Палубы: {string.Join("", hitSegments.Select(s => s ? "█" : "□"))}");
            }

            
            public bool IsCellOnShip(int x, int y)
            {
                if (IsHorizontal)
                    return y == StartY && x >= StartX && x < StartX + Length;
                return x == StartX && y >= StartY && y < StartY + Length;
            }

            public bool IsSegmentHit(int x, int y)
            {
                if (!IsCellOnShip(x, y)) return false;
                int segment = IsHorizontal ? x - StartX : y - StartY;
                return hitSegments[segment];
            }

            public bool IsDestroyed => Hits == Length;
        }


        class GameField
        {
            private const int Size = 10;
            private Ship[,] grid;
            private List<Ship> ships;
            private bool[,] missShots;
            private int totalShots;
            private int successfulHits;

            public GameField()
            {
                grid = new Ship[Size + 1, Size + 1];
                ships = new List<Ship>();
                missShots = new bool[Size + 1, Size + 1];
                totalShots = 0;
                successfulHits = 0;

                for (int i = 1; i <= Size; i++)
                    for (int j = 1; j <= Size; j++)
                        grid[i, j] = null;
            }

            public bool AddShip(Ship ship)
            {
                if (!ValidateShipPlacement(ship))
                    return false;

                for (int i = 0; i < ship.Length; i++)
                {
                    int x = ship.IsHorizontal ? ship.StartX + i : ship.StartX;
                    int y = ship.IsHorizontal ? ship.StartY : ship.StartY + i;
                    grid[x, y] = ship;
                }

                ships.Add(ship);
                return true;
            }

            private bool ValidateShipPlacement(Ship ship)
            {
                if (ship.IsHorizontal)
                {
                    if (ship.StartX < 1 || ship.StartX + ship.Length - 1 > Size ||
                        ship.StartY < 1 || ship.StartY > Size)
                        return false;

                    for (int i = 0; i < ship.Length; i++)
                        if (grid[ship.StartX + i, ship.StartY] != null)
                            return false;

                    for (int dx = -1; dx <= 1; dx++)
                        for (int dy = -1; dy <= 1; dy++)
                            for (int i = -1; i <= ship.Length; i++)
                            {
                                int checkX = ship.StartX + i + dx;
                                int checkY = ship.StartY + dy;
                                if (checkX >= 1 && checkX <= Size && checkY >= 1 && checkY <= Size)
                                    if (grid[checkX, checkY] != null)
                                        return false;
                            }
                }
                else
                {
                    if (ship.StartX < 1 || ship.StartX > Size ||
                        ship.StartY < 1 || ship.StartY + ship.Length - 1 > Size)
                        return false;

                    for (int i = 0; i < ship.Length; i++)
                        if (grid[ship.StartX, ship.StartY + i] != null)
                            return false;

                    for (int dx = -1; dx <= 1; dx++)
                        for (int dy = -1; dy <= 1; dy++)
                            for (int i = -1; i <= ship.Length; i++)
                            {
                                int checkX = ship.StartX + dx;
                                int checkY = ship.StartY + i + dy;
                                if (checkX >= 1 && checkX <= Size && checkY >= 1 && checkY <= Size)
                                    if (grid[checkX, checkY] != null)
                                        return false;
                            }
                }
                return true;
            }

            public int ReceiveShot(int x, int y)
            {
                if (x < 1 || x > Size || y < 1 || y > Size)
                {
                    Console.WriteLine("Ошибка: координаты вне поля (1-10)");
                    return -1;
                }

                totalShots++;

                if (missShots[x, y])
                {
                    Console.WriteLine("Сюда уже стреляли!");
                    return 0;
                }

                if (grid[x, y] == null)
                {
                    missShots[x, y] = true;
                    Console.WriteLine($"Промах! ({x},{y})");
                    return 0;
                }

                Ship ship = grid[x, y];
                int result = ship.Hit(x, y);

                if (result == 2)
                {
                    successfulHits += ship.Length;
                    Console.WriteLine($"Попадание! {ship.Type} убит!");
                    MarkDestroyedShipArea(ship);
                }
                else if (result == 1)
                {
                    Console.WriteLine($"Попадание! {ship.Type} повреждён");
                }

                return result;
            }

            private void MarkDestroyedShipArea(Ship ship)
            {
                for (int dx = -1; dx <= 1; dx++)
                {
                    for (int dy = -1; dy <= 1; dy++)
                    {
                        for (int i = 0; i < ship.Length; i++)
                        {
                            int x = ship.IsHorizontal ? ship.StartX + i + dx : ship.StartX + dx;
                            int y = ship.IsHorizontal ? ship.StartY + dy : ship.StartY + i + dy;

                            if (x >= 1 && x <= Size && y >= 1 && y <= Size)
                            {
                                if (grid[x, y] == null && !missShots[x, y])
                                    missShots[x, y] = true;
                            }
                        }
                    }
                }
            }

            public bool AllShipsDestroyed()
            {
                foreach (Ship ship in ships)
                {
                    if (ship.IsDestroyed == false)
                    {
                        return false; 
                    }
                }
                return true; 
            }

            public void PrintField(bool hideShips)
            {
                Console.WriteLine("\n    " + string.Join("  ", Enumerable.Range(1, Size).Select(i => i.ToString().PadLeft(2))));
                Console.WriteLine(" " + new string('─', Size * 3));


                for (int y = 1; y <= Size; y++)
                {
                    Console.Write($"{y,2} │");

                    for (int x = 1; x <= Size; x++)
                    {
                        char symbol = ' ';

                        if (missShots[x, y])
                            symbol = '∘';
                        else if (grid[x, y] != null && grid[x, y].IsSegmentHit(x, y))
                            symbol = '█';
                        else if (!hideShips && grid[x, y] != null)
                            symbol = '■';
                        else if (hideShips && grid[x, y] != null)
                            symbol = '~';
                        else
                            symbol = '~';

                        if (missShots[x, y] && grid[x, y] == null)
                            symbol = '○';

                        if (grid[x, y] != null && grid[x, y].IsDestroyed && !hideShips)
                            symbol = '☠';
                        else if (grid[x, y] != null && grid[x, y].IsSegmentHit(x, y))
                            symbol = '▓';

                        Console.Write($" {symbol} ");
                    }
                    Console.WriteLine("│");
                }
                Console.WriteLine("   " + new string('─', Size * 3));
            }

            public void PrintDetailedStatus()
            {
                Console.WriteLine($"\n📊 Статистика: Выстрелов: {totalShots} | Попаданий: {successfulHits} | Осталось кораблей: {ships.Count(s => !s.IsDestroyed)}");
                Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
                foreach (var ship in ships)
                    ship.DisplayStatus();
                Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
            }

            public int TotalShots => totalShots;
        }

        class BattleManager
        {
            private GameField field;
            private Random random;

            public BattleManager()
            {
                field = new GameField();
                random = new Random();
            }

            public void InitializeGame()
            {
                var shipsConfig = new[]
                {
                new { Type = "Линкор", Length = 4, StartX = 1, StartY = 1, Horizontal = true },
                new { Type = "Крейсер", Length = 3, StartX = 3, StartY = 3, Horizontal = false },
                new { Type = "Крейсер", Length = 3, StartX = 7, StartY = 8, Horizontal = true },
                new { Type = "Эсминец", Length = 2, StartX = 5, StartY = 1, Horizontal = false },
                new { Type = "Эсминец", Length = 2, StartX = 8, StartY = 4, Horizontal = true },
                new { Type = "Эсминец", Length = 2, StartX = 2, StartY = 6, Horizontal = false },
                new { Type = "Катер", Length = 1, StartX = 4, StartY = 8, Horizontal = true },
                new { Type = "Катер", Length = 1, StartX = 9, StartY = 2, Horizontal = true },
                new { Type = "Катер", Length = 1, StartX = 6, StartY = 5, Horizontal = true },
                new { Type = "Катер", Length = 1, StartX = 10, StartY = 10, Horizontal = true }
            };

                foreach (var config in shipsConfig)
                {
                    var ship = new Ship(config.Type, config.Length, config.StartX, config.StartY, config.Horizontal);
                    if (!field.AddShip(ship))
                        Console.WriteLine($"Не удалось разместить {config.Type}");
                }
            }

            public void Run()
            {
                InitializeGame();

                Console.WriteLine("╔════════════════════════════════════════╗");
                Console.WriteLine("║           ИГРА МОРСКОЙ БОЙ             ║");
                Console.WriteLine("║    Расстановка кораблей выполнена      ║");
                Console.WriteLine("╚════════════════════════════════════════╝");

                Console.WriteLine("\nНачальная расстановка (режим отладки):");
                field.PrintField(false);

                Console.WriteLine("\nНажмите любую клавишу для начала игры...");
                Console.ReadKey();

                while (!field.AllShipsDestroyed())
                {
                    Console.Clear();
                    Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
                    Console.WriteLine("                    МОРСКОЙ БОЙ                    ");
                    Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");

                    field.PrintField(true);
                    field.PrintDetailedStatus();

                    Console.WriteLine("\n🎯 Введите координаты выстрела (X Y) или 'q' для выхода:");
                    string input = Console.ReadLine()?.Trim();

                    if (input?.ToLower() == "q")
                    {
                        Console.WriteLine("Игра прервана...");
                        return;
                    }

                    string[] coords = input?.Split(' ');
                    if (coords?.Length != 2 || !int.TryParse(coords[0], out int x) || !int.TryParse(coords[1], out int y))
                    {
                        Console.WriteLine("❌ Некорректный ввод! Используйте формат: число число (например: 5 3)");
                        Console.WriteLine("Нажмите любую клавишу для продолжения...");
                        Console.ReadKey();
                        continue;
                    }

                    Console.Clear();
                    int result = field.ReceiveShot(x, y);

                    if (result == -1)
                    {
                        Console.WriteLine("Нажмите любую клавишу для продолжения...");
                        Console.ReadKey();
                        continue;
                    }


                    if (result == 0 && field.AllShipsDestroyed() == false)
                    {
                        Console.WriteLine("❌ Промах! Ход соперника...");
                    }

                    Console.WriteLine("\nНажмите любую клавишу для продолжения...");
                    Console.ReadKey();
                }

                Console.Clear();
                Console.WriteLine("\n🎉🎊✨ ПОБЕДА! ✨🎊🎉");
                Console.WriteLine($"Все корабли противника уничтожены!");
                Console.WriteLine($"🏆 Количество выстрелов: {field.TotalShots}");
                Console.WriteLine($"⭐ Точность: {((double)field.TotalShots > 0 ? (int)((field.TotalShots - (field.TotalShots - GetHitCount())) / (double)field.TotalShots * 100) : 0)}%");
                Console.WriteLine("\nФинальное поле:");
                field.PrintField(false);
                Console.WriteLine("\nИгра завершена! Нажмите любую клавишу для выхода...");
                Console.ReadKey();
            }

            private int GetHitCount()
            {

                for (int i = 1; i <= 10; i++)
                    for (int j = 1; j <= 10; j++)
                    {
                        var shot = typeof(GameField).GetField("missShots", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                    }
                return 0;
            }
        }

        class Programm
        {
            static void Main(string[] args)
            {
                Console.OutputEncoding = System.Text.Encoding.UTF8;
                Console.Title = "Морской Бой - Naval Battle";

                var game = new BattleManager();
                game.Run();
            }
        }
    }
}
