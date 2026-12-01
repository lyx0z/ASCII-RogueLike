using Roguelike.Core.Root;
using Roguelike.Core.World;

namespace Roguelike.Core.Items;

public class HealingPotion(Position position, int bonus) : Item(Cell.HealingGourd, position)
{
    protected override void ApplyBonus(Player player, ActionLog log)
    {
        player.Heal(bonus);
        log.Add($"You drink the gourd and heal up to {player.Hp} HP");
    }
}
