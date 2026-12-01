using Roguelike.Core.Root;
using Roguelike.Core.World;

namespace Roguelike.Core.Items;

public abstract class Item(Cell type, Position position) : Entity(type, position)
{
    public void PickUp(Player player, ActionLog log)
    {
        ApplyBonus(player, log);
    }

    protected abstract void ApplyBonus(Player player, ActionLog log);
}
