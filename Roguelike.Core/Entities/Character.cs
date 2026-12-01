using Roguelike.Core.World;

namespace Roguelike.Core;

public abstract class Character(Cell type, Position position, int hp, int attack)
    : Entity(type, position)
{
    public int Hp { get; protected set; } = hp;
    public int Attack { get; protected set; } = attack;
    public bool IsDead => Hp <= 0;

    private void TakeDamage(int amount) => Hp -= amount;

    public void DealDamage(Character target) => target.TakeDamage(Attack);
}
