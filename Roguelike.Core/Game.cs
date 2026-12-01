using System.Text;
using Roguelike.Core.Entities;
using Roguelike.Core.Items;
using Roguelike.Core.World;

namespace Roguelike.Core.Root;

public class Game
{
    private readonly IBoardPrinter boardPrinter;
    private readonly IInputReader inputReader;
    private Player player = null!;
    private Board board = null!;
    private Enemy yurei = null!;
    private Direction direction;
    private bool running = true;
    private HealingPotion potion = null!;
    private readonly Random random = new();
    private Weapon weapon = null!;
    private List<Item> itemList = null!;
    private List<Entity> entities = [];
    private readonly ActionLog log = new();

    public Game(IBoardPrinter boardPrinter, IInputReader inputReader)
    {
        this.boardPrinter = boardPrinter;
        this.inputReader = inputReader;
        NewGame();
    }

    private void NewGame()
    {
        board = new Board();
        itemList = [];
        player = new Player(PickFreeCell());
        yurei = new Enemy(Cell.Yurei, PickFreeCell(), 11, 4);
        direction = default;
        potion = new HealingPotion(PickFreeCell(), 10);
        itemList.Add(potion);
        weapon = Weapon.PickRandomWeapon(PickFreeCell());
        itemList.Add(weapon);
        log.Clear();
        entities = [weapon, yurei, potion];
    }

    public void Start()
    {
        while (running)
        {
            boardPrinter.Print(board.board, player, entities, log);

            if (player.IsDead)
            {
                GameOver();
                continue;
            }

            direction = inputReader.ReadDirection(direction);
            var nextPosition = player.NextPos(direction);

            if (!yurei.IsDead && nextPosition == yurei.Position)
            {
                Fight();
                if (yurei.IsDead)
                {
                    entities.Remove(yurei);
                }
            }
            else if (board.board[nextPosition.Row, nextPosition.Col] != Cell.Wall)
            {
                player.MoveTo(direction);
            }

            PickUpItem();
        }
    }

    private void GameOver()
    {
        boardPrinter.PrintGameOver();
        if (inputReader.ReadKeyGameOver())
        {
            NewGame();
        }
        else
        {
            running = false;
        }
    }

    private Position PickFreeCell()
    {
        var validPositions = new List<Position>();
        for (var row = 0; row < board.board.GetLength(0); row++)
        for (var col = 0; col < board.board.GetLength(1); col++)
        {
            var pos = new Position(row, col);
            var isTaken =
                (player != null && pos == player.Position)
                || (yurei != null && pos == yurei.Position)
                || itemList.Any(i => i.Position == pos);

            if (board.board[row, col] == Cell.Floor && !isTaken)
            {
                validPositions.Add(pos);
            }
        }
        return validPositions[random.Next(validPositions.Count)];
    }

    private void PickUpItem()
    {
        var item = itemList.SingleOrDefault(i => i.Position == player.Position);
        if (item == null)
        {
            return;
        }
        item.PickUp(player, log);
        itemList.Remove(item);
        entities.Remove(item);
    }

    private void Fight()
    {
        player.DealDamage(yurei);
        log.Add($"You hit the Yurei for {player.Attack} damage");

        if (yurei.IsDead)
        {
            log.Add("You defeated the Yurei!");
        }
        else
        {
            yurei.DealDamage(player);
            log.Add($"The Yurei hits you for {yurei.Attack} damage");
        }
    }
}
