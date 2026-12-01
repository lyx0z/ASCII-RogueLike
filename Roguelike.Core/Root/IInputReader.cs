using Roguelike.Core.World;

namespace Roguelike.Core.Root;

public interface IInputReader
{
    Direction ReadDirection(Direction currentDirection);
    bool ReadKeyGameOver();
}
