using Roguelike.Core.World;

namespace Roguelike.Core;

public abstract class Entity(Cell type, Position position)
{
    public Cell Type { get; } = type;
    public Position Position { get; protected set; } = position;
}
