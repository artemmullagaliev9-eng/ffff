using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;

class Board
{
    public static readonly int[] Sizes = { 4, 3, 3, 2, 2, 2, 1, 1, 1, 1 };
    public int[,] Ship = new int[10, 10];       // 0 - вода, інакше номер корабля
    public bool[,] Shot = new bool[10, 10];
    public List<int> Hp = new List<int>();      // цілі палуби кожного корабля

    public static bool Inside(int x, int y) { return x >= 0 && y >= 0 && x < 10 && y < 10; }
    public bool Full { get { return Hp.Count == Sizes.Length; } }
    public int Alive { get { return Hp.Count(h => h > 0); } }

    // Кораблі не торкаються навіть кутами
    public bool CanPlace(int x, int y, int len, bool hor)
    {
        for (int i = 0; i < len; i++)
        {
            int cx = x + (hor ? i : 0), cy = y + (hor ? 0 : i);
            if (!Inside(cx, cy)) return false;
            for (int dx = -1; dx <= 1; dx++)
                for (int dy = -1; dy <= 1; dy++)
                    if (Inside(cx + dx, cy + dy) && Ship[cx + dx, cy + dy] != 0) return false;
        }
        return true;
    }

    public void Place(int x, int y, int len, bool hor)
    {
        Hp.Add(len);
        for (int i = 0; i < len; i++)
            Ship[x + (hor ? i : 0), y + (hor ? 0 : i)] = Hp.Count;
    }

    public void Randomize(Random r)
    {
        int fails = 0;
        while (!Full)
        {
            int x = r.Next(10), y = r.Next(10), len = Sizes[Hp.Count];
            bool hor = r.Next(2) == 0;
            if (CanPlace(x, y, len, hor)) Place(x, y, len, hor);
            else if (++fails > 500)
            {
                Ship = new int[10, 10];
                Hp.Clear();
                fails = 0;
            }
        }
    }

    // 0 - мимо, 1 - влучання, 2 - потоплено
    public int Fire(int x, int y)
    {
        Shot[x, y] = true;
        int id = Ship[x, y];
        if (id == 0) return 0;
        if (--Hp[id - 1] > 0) return 1;
        for (int cx = 0; cx < 10; cx++)
            for (int cy = 0; cy < 10; cy++)
                if (Ship[cx, cy] == id)
                    for (int dx = -1; dx <= 1; dx++)
                        for (int dy = -1; dy <= 1; dy++)
                            if (Inside(cx + dx, cy + dy)) Shot[cx + dx, cy + dy] = true;
        return 2;
    }
}

class Program
{
    const string Letters = "АБВГДЕЖЗИК";
    static readonly Random Rng = new Random();
    static Board mine, foe;
    static int curX, curY, wins, losses;
    static bool horizontal = true;
    static string message = "";

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.CursorVisible = false;
        while (Play()) { }
        Console.ResetColor();
        Console.CursorVisible = true;
    }

    // Повертає false, якщо гравець виходить
    static bool Play()
    {
        mine = new Board();
        foe = new Board();
        foe.Randomize(Rng);
        message = "Поставте флот: Enter - поставити, R - повернути, A - авто";
        Console.Clear();

        while (true)
        {
            Draw(false);
            var key = Console.ReadKey(true).Key;
            if (key == ConsoleKey.Escape) return false;
            if (key == ConsoleKey.N) return true;
            if (key == ConsoleKey.LeftArrow) curX = (curX + 9) % 10;
            if (key == ConsoleKey.RightArrow) curX = (curX + 1) % 10;
            if (key == ConsoleKey.UpArrow) curY = (curY + 9) % 10;
            if (key == ConsoleKey.DownArrow) curY = (curY + 1) % 10;

            if (!mine.Full)
            {
                if (key == ConsoleKey.R) horizontal = !horizontal;
                if (key == ConsoleKey.A) mine.Randomize(Rng);
                if (key == ConsoleKey.Enter)
                {
                    int len = Board.Sizes[mine.Hp.Count];
                    if (mine.CanPlace(curX, curY, len, horizontal)) mine.Place(curX, curY, len, horizontal);
                    else message = "Тут не можна: кораблі не мають торкатися";
                }
                if (mine.Full) message = "До бою! Стрілки - приціл, Enter - вогонь";
                continue;
            }

            if (key != ConsoleKey.Enter || foe.Shot[curX, curY]) continue;

            int result = foe.Fire(curX, curY);
            Report("Ви", curX, curY, result);
            if (result == 0) EnemyTurn();

            if (foe.Alive == 0 || mine.Alive == 0)
            {
                bool won = foe.Alive == 0;
                if (won) wins++; else losses++;
                message = (won ? "ПЕРЕМОГА!" : "ВАШ ФЛОТ ЗАТОПЛЕНО.") + " Enter - ще раз, Esc - вихід";
                Draw(true);
                while (true)
                {
                    var k = Console.ReadKey(true).Key;
                    if (k == ConsoleKey.Enter) return true;
                    if (k == ConsoleKey.Escape) return false;
                }
            }
        }
    }

    static void EnemyTurn()
    {
        int result = 1;
        while (result != 0 && mine.Alive > 0)
        {
            Draw(false);
            Thread.Sleep(800);
            int x, y;
            Aim(out x, out y);
            result = mine.Fire(x, y);
            Report("Ворог", x, y, result);
        }
    }

    // Противник бачить лише свої постріли: добиває поранений корабель
    static void Aim(out int x, out int y)
    {
        var free = new List<int>();
        var wounded = new List<int>();
        for (int i = 0; i < 100; i++)
        {
            int cx = i % 10, cy = i / 10, id = mine.Ship[cx, cy];
            if (!mine.Shot[cx, cy]) free.Add(i);
            else if (id != 0 && mine.Hp[id - 1] > 0) wounded.Add(i);
        }

        var targets = free.Where(f => wounded.Any(w =>
        {
            int dx = Math.Abs(f % 10 - w % 10), dy = Math.Abs(f / 10 - w / 10);
            if (dx + dy != 1) return false;
            // якщо напрямок уже відомий, стріляємо тільки вздовж нього
            if (wounded.Count < 2) return true;
            return wounded[0] / 10 == wounded[1] / 10 ? dy == 0 : dx == 0;
        })).ToList();

        // пошук "у шаховому порядку"
        if (targets.Count == 0) targets = free.Where(f => (f % 10 + f / 10) % 2 == 0).ToList();
        if (targets.Count == 0) targets = free;

        int pick = targets[Rng.Next(targets.Count)];
        x = pick % 10;
        y = pick / 10;
    }

    static void Report(string who, int x, int y, int result)
    {
        string what = result == 0 ? "мимо" : result == 1 ? "влучання!" : "потоплено!";
        message = who + ": " + Letters[x] + (y + 1) + " - " + what;
    }

    static void Draw(bool reveal)
    {
        Console.SetCursorPosition(0, 0);
        Write("\n  МОРСЬКИЙ БІЙ", ConsoleColor.Yellow);
        Write("     перемоги " + wins + ", поразки " + losses + "      \n\n", ConsoleColor.Gray);
        Write("   Ваш флот                    Противник\n", ConsoleColor.White);
        string header = "   " + string.Join(" ", Letters.ToCharArray());
        Write(header + "          " + header + "\n", ConsoleColor.DarkGray);

        for (int y = 0; y < 10; y++)
        {
            DrawRow(mine, y, true, !mine.Full);
            Write("       ", ConsoleColor.Gray);
            DrawRow(foe, y, reveal, mine.Full && !reveal);
            Console.WriteLine();
        }

        Write("\n  Кораблів: у вас " + (mine.Full ? mine.Alive : mine.Hp.Count) + ", у ворога " + foe.Alive + "     \n", ConsoleColor.Gray);
        Write("  " + message.PadRight(70) + "\n", ConsoleColor.Cyan);
        Write("  N - нова гра, Esc - вихід\n", ConsoleColor.DarkGray);
        Console.ResetColor();
    }

    static void DrawRow(Board b, int y, bool reveal, bool cursor)
    {
        Write((y + 1).ToString().PadLeft(2) + " ", ConsoleColor.DarkGray);
        for (int x = 0; x < 10; x++)
        {
            string c = "~";
            var color = ConsoleColor.DarkCyan;
            int id = b.Ship[x, y];
            if (b.Shot[x, y] && id == 0) { c = "•"; color = ConsoleColor.White; }
            else if (b.Shot[x, y]) { c = "X"; color = b.Hp[id - 1] == 0 ? ConsoleColor.DarkRed : ConsoleColor.Yellow; }
            else if (reveal && id != 0) { c = "■"; color = ConsoleColor.Green; }

            // силует корабля, який ставимо
            if (b == mine && !b.Full)
            {
                int len = Board.Sizes[b.Hp.Count];
                int along = horizontal ? x - curX : y - curY;
                bool sameLine = horizontal ? y == curY : x == curX;
                if (sameLine && along >= 0 && along < len)
                {
                    c = "■";
                    color = b.CanPlace(curX, curY, len, horizontal) ? ConsoleColor.Yellow : ConsoleColor.Red;
                }
            }

            bool aim = cursor && b == foe && x == curX && y == curY;
            if (aim) Console.BackgroundColor = ConsoleColor.DarkYellow;
            Write(c, color);
            Console.ResetColor();
            Write(" ", color);
        }
    }

    static void Write(string s, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.Write(s);
    }
}