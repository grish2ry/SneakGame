using System;
using System.CodeDom.Compiler;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Security;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
namespace SneakGame
{
    public class Apple
    {
        public List<List<int>> Apples = new List<List<int>>();

        public List<List<int>> PlaceForApples = new List<List<int>>();

        private Random rand1 = new Random();
        private ConsoleColor appleColor;

        public Apple(ConsoleColor color)
        {
            this.appleColor = color;
            Apples = new List<List<int>>
            {
                new List<int> {1, 1},
                new List<int> {4, 4},
                new List<int> {5, 5},
            };

            int width = Console.BufferWidth - 1;
            int height = Console.BufferHeight - 1;
            for (int i = 0; i <= width; i++)
            {
                for (int j = 0; j <= height; j++)
                {
                    PlaceForApples.Insert(0, new List<int> { i, j });
                }
            }
            List<List<int>> removes = new List<List<int>>
            {
                new List<int> {10, 10}, 
                new List<int> {9, 10},  
                new List<int> {8, 10}, 
                new List<int> {1, 1},
                new List<int> {4, 4},
                new List<int> {5, 5},

            };
            foreach (var item in removes)
            {
                PlaceForApples.Remove(item);
            }
        }
        public void generateNewApple(Sneak sneak, List<int> point)
        {

            Console.ForegroundColor = ConsoleColor.Black;
            Console.SetCursorPosition(point[0], point[1]);
            Console.Write(' ');
            List<int> newApple = PlaceForApples[rand1.Next(0, PlaceForApples.Count - 1)];
            PlaceForApples.Insert(0, point);
            Apples.RemoveAll(a => a[0] == point[0] && a[1] == point[1]);
            Apples.Insert(0, newApple);
        
        }
        
        public void DrawApple()
        {
            foreach(var Draw in Apples)
                Game.DrawPixel(Draw[0], Draw[1], appleColor);
        }
    }


    class Game
    {
        private static Dictionary<char, int> keys = new Dictionary<char, int>()
        {
            {'w', 0},
            {'a', 1},
            {'d', 2},
            {'s', 3}
        };
        private static Sneak sneak = new Sneak(ConsoleColor.DarkCyan);



        private static Apple apple = new Apple(ConsoleColor.Red);
        public static void DrawPixel(int x, int y, ConsoleColor color)
        {
            Console.SetCursorPosition(x, y);
            Console.ForegroundColor = color;
            Console.Write('█');
            Console.SetCursorPosition(0, 0);
        }

        public static void move(int x, int y, ConsoleColor color)
        {

        }

        static void Main(string[] args)
        {
            Console.CursorVisible = false;
            int width = Console.WindowWidth;
            int height = Console.WindowHeight;
            var olddirection = 'd';
            var direction = 'd';
            Console.Clear();

            Console.SetCursorPosition(width / 2 - 15, height / 2 - 1);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Press enter to start sneak game");


            var flag = false;

                while (true)
                {
                    if(!flag && Console.ReadKey().Key == ConsoleKey.Enter){
                        flag = true;
                        Console.Clear();
                    }
                    if(flag){
                    if (Console.KeyAvailable)
                    {
                        var key = Console.ReadKey();
                        if (key.Key == ConsoleKey.Escape)
                        {
                            Console.Clear();
                            break;
                        }
                        else
                        {
                            direction = key.KeyChar;
                            Console.ForegroundColor = ConsoleColor.Black;
                            Console.SetCursorPosition(0, 0);
                            Console.Write(' ');
                            if (keys[direction] + keys[olddirection] == 3)
                            {
                                direction = olddirection;
                            }
                        }
                    }

                    if (!sneak.move(direction, apple))
                    {
                        Console.Clear();
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.SetCursorPosition(width / 2 - 15, height / 2 - 1);
                        Console.WriteLine("Game over(((, press escape to exit");
                        while(true){
                            if (Console.ReadKey().Key == ConsoleKey.Escape){
                                Console.Clear();
                                break;
                            }
                        }

                        break;
                        
                    }

                    olddirection = direction;
                    sneak.Draw();
                    apple.DrawApple();
                    Thread.Sleep(50);
                    }
                }
        }
    }
}
