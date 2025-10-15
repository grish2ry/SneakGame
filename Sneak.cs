
namespace SneakGame;
    public class Sneak
    {
        private List<List<int>> sneak = new List<List<int>>();
        private int len = 1;
        private ConsoleColor color;

    public Sneak(ConsoleColor color = ConsoleColor.White)
    {
        this.color = color;
        sneak = new List<List<int>>
            {
                new List<int> {10, 10}, // голова
                new List<int> {9, 10},  // тело
                new List<int> {8, 10}   // хвост
            };
        len = sneak.Count;
    }
    public bool checkApple(int x, int y)
    {
        return sneak.Any(s => s[0] == x && s[1] == y);
    }
    public bool move(char key, Apple apple)
    {
        int width = Console.BufferWidth;
        int height = Console.BufferHeight;

        switch (key)
        {
            case 'w':
                var w = (sneak[0][1] - 1) % (height - 1) < 0 ? height - 1 : (sneak[0][1] - 1) % (height - 1);
                sneak.Insert(0, new List<int> { sneak[0][0] % width, w });
                break;
            case 'a':
                var a = (sneak[0][0] - 1) % (width - 1) < 0 ? width - 1 : (sneak[0][0] - 1) % (width - 1);
                sneak.Insert(0, new List<int> { a, sneak[0][1] % height });
                break;
            case 's':
                var s = (sneak[0][1] + 1) % (height - 1) <= 0 ? height - 1 : (sneak[0][1] + 1) % (height - 1);
                sneak.Insert(0, new List<int> { sneak[0][0] % width, s });
                break;
            case 'd':
                var d = (sneak[0][0] + 1) % (width - 1) <= 0 ? width - 1 : (sneak[0][0] + 1) % (width - 1);
                sneak.Insert(0, new List<int> { d, sneak[0][1] % height });
                break;
            default:
                break;
        }
        if (apple.Apples.Any(s => s[0] == sneak[0][0] && s[1] == sneak[0][1]))
        {
            apple.PlaceForApples.RemoveAll(a => a == sneak[0]);
            len++;
            apple.generateNewApple(this, sneak[0]);
            
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Black;
            Console.SetCursorPosition(sneak[sneak.Count - 1][0], sneak[sneak.Count - 1][1]);
            Console.Write(' ');
            sneak.RemoveAt(sneak.Count - 1);
            apple.PlaceForApples.Insert(0, sneak[sneak.Count-1]);
            
        }
        if (sneak.Count(s => s[0] == sneak[0][0] && s[1] == sneak[0][1]) > 1)
            return false;
        return true;

    }

        public void Draw()
        {
            for (int i = 0; i < len; i++)
            {
                if (i == 0)
                    Game.DrawPixel(sneak[i][0], sneak[i][1], ConsoleColor.Green);
                else
                    Game.DrawPixel(sneak[i][0], sneak[i][1], color);
            }
        }
    }

