using System;
using System.Diagnostics;
using System.Threading;

internal class Program
{
    // Константы
    const int Width = 100;
    const int Height = 13;
    const int TimeoutMs = 70;
    const int GroundLevel = 12;

    // Игровые переменные 
    static int posX;
    static int posY = 0;
    static int jetPoint = Width / 2;
    static int hp = 10;
    static Random rnd = new Random();
    static Stopwatch sw = new Stopwatch();

    static void Main()
    {
        posX = rnd.Next(Width);

        while (hp > 0)
        {
            DrawGame();
            ShowHP();

            char action = GetInput();
            ProcessInput(action);

            UpdateGame();

            Thread.Sleep(20);
            Console.Clear();
        }

        Console.WriteLine("Игра окончена!");
    }

    static void DrawGame()
    {
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                if (x == posX && y == posY)
                    Console.Write("|"); // Враг
                else if (y == GroundLevel)
                    Console.Write('N'); // Земля
                else if (y == GroundLevel - 1 && Math.Abs(x - jetPoint) <= 1)
                    Console.Write("="); // Игрок
                else
                    Console.Write(" ");
            }
            Console.WriteLine();
        }
    }

    static void ShowHP()
    {
        for (int i = 0; i < hp; i++)
            Console.Write("♡");
        Console.WriteLine();
    }

    static char GetInput()
    {
        sw.Restart();
        char action = ' ';

        while (sw.ElapsedMilliseconds < TimeoutMs)
        {
            if (Console.KeyAvailable)
            {
                action = Console.ReadKey(true).KeyChar;
                if (action == 'a' || action == 'd')
                    break;
            }
            Thread.Sleep(50);
        }

        return action;
    }

    static void ProcessInput(char action)
    {
        if (action == 'a' && jetPoint > 1)
            jetPoint--;
        else if (action == 'd' && jetPoint < Width - 2)
            jetPoint++;
    }

    static void UpdateGame()
    {
        if (posY >= Height - 2)
        {
            if (Math.Abs(jetPoint - posX) <= 1)
                hp--;

            posY = 0;
            posX = rnd.Next(Width);
        }
        else
        {
            posY++;
        }
    }
}
