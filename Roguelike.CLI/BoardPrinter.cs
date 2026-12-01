using System.Text;
using Roguelike.Core;
using Roguelike.Core.Entities;
using Roguelike.Core.Items;
using Roguelike.Core.Root;
using Roguelike.Core.World;

namespace Roguelike.CLI;

public class BoardPrinter : IBoardPrinter
{
    public void Print(
        Cell[,] board,
        Player player,
        Enemy enemy,
        Item healingGourd,
        Item weapon,
        ActionLog log
    )
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.White;

        for (var row = 0; row < board.GetLength(0); row++)
        {
            for (var col = 0; col < board.GetLength(1); col++)
            {
                var here = new Position(row, col);
                var cell = board[row, col];

                if (weapon.Position == here && !weapon.PickedUp)
                {
                    cell = weapon.Type;
                }
                if (healingGourd.Position == here && !healingGourd.PickedUp)
                {
                    cell = healingGourd.Type;
                }
                if (enemy.Position == here && !enemy.IsDead)
                {
                    cell = enemy.Type;
                }
                if (player.Position == here)
                {
                    cell = Cell.Player;
                }

                Console.ForegroundColor = ChooseColor(cell);
                Console.Write(ChooseSymbol(cell));
            }

            Console.WriteLine();
        }
        PrintStats(player);
        PrintLog(log);
    }

    private static string ChooseSymbol(Cell cell) =>
        cell switch
        {
            Cell.Wall => "＃",
            Cell.Floor => "・",
            Cell.Player => "忍",
            Cell.Yurei => "Ｙ",
            Cell.HealingGourd => "！",
            Cell.Katana => "／",
            Cell.Naginata => "↿ ",
            Cell.Sai => "Ψ ",
            _ => "？",
        };

    private static ConsoleColor ChooseColor(Cell cell) =>
        cell switch
        {
            Cell.Player => ConsoleColor.DarkRed,
            Cell.HealingGourd => ConsoleColor.Green,
            Cell.Katana or Cell.Naginata or Cell.Sai => ConsoleColor.Red,
            _ => ConsoleColor.White,
        };

    private static void PrintStats(Player player)
    {
        Console.WriteLine(
            $"""
            ╔══════════════════════════════╗
            ║ STATS                        ║
            ╟──────────────────────────────╢
            ║ HP     {player.Hp, -22}║
            ║ Attack {player.Attack, -22}║
            ╚══════════════════════════════╝
            """
        );
    }

    private static void PrintLog(ActionLog log)
    {
        Console.WriteLine("╔══════════════════════════════════════════╗");
        foreach (var message in log.Messages)
        {
            Console.WriteLine($"║ {message, -40} ║");
        }
        Console.WriteLine("╚══════════════════════════════════════════╝");
    }

    public void PrintGameOver()
    {
        var gameOverText = """
            ████████████████████████████
                  ████
                 ████            ████
                ███████████      ████     ▄██
               ████     ████     ████  ▄███▀
              ████  ▄   ████     ████▄███▀
             ████  ▀██▄████      ██████▀
            ███▀     █████       ████
                    ████         ████        ██
                   ████          ████        ██
                 ▄████           ██████████████
               ▄███▀

                  D   E   A   T   H
            """;
        Console.ForegroundColor = ConsoleColor.DarkRed;
        for (var i = 0; i < 4; i++)
        {
            Console.Clear();
            Console.WriteLine(gameOverText);
            Thread.Sleep(400);

            Console.Clear();
            Thread.Sleep(200);
        }
        Console.WriteLine(gameOverText);
        Console.WriteLine("   Press SPACE to continue");
        Console.ResetColor();
    }
}
