using Roguelike.Core.Entities;
using Roguelike.Core.Items;
using Roguelike.Core.World;

namespace Roguelike.Core.Root;

public interface IBoardPrinter
{
    void Print(
        Cell[,] board,
        Player player,
        Enemy enemy,
        Item healingGourd,
        Item weapon,
        ActionLog log
    );
    void PrintGameOver();
}
