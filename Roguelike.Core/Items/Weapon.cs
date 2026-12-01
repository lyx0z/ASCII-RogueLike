using Roguelike.Core.Root;
using Roguelike.Core.World;

namespace Roguelike.Core.Items;

public class Weapon(Cell type, Position position, int bonus) : Item(type, position)
{
    public static Weapon CreateRandomWeapon(Position position)
    {
        return Random.Shared.Next(0, 3) switch
        {
            0 => new Weapon(Cell.Naginata, position, 6),
            1 => new Weapon(Cell.Sai, position, 2),
            _ => new Weapon(Cell.Katana, position, 4),
        };
    }

    protected override void ApplyBonus(Player player, ActionLog log)
    {
        player.AddAttack(bonus);
        log.Add($"You picked up a {Type}!");
    }
}
