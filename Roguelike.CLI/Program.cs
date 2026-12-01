using Roguelike.Core;
using Roguelike.Core.Root;

namespace Roguelike.CLI;

internal static class Program
{
    private static readonly Game game = new(new BoardPrinter(), new ConsoleInputReader());

    public static void Main()
    {
        game.Start();
    }
}
