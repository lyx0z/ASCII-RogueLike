using Roguelike.Core.Items;
using Roguelike.Core.World;

namespace Roguelike.Core.Root;

public interface IBoardPrinter
{
    void Print(Cell[,] board, Player player, List<Entity> entities, ActionLog log);
    void PrintGameOver();
}
