using Roguelike.Core.World;

namespace Roguelike.Core.Entities;

public class Enemy(Cell type, Position startPosition, int hp, int attack)
    : Character(type, startPosition, hp, attack);
