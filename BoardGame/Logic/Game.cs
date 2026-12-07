using BoardGame.Models;

namespace BoardGame.Logic;

/// <summary>Управляет партией независимо от способа отображения.</summary>
public class Game
{
    private readonly List<Player> players;
    private readonly Board board = new();
    private readonly Dice dice = new();
    private readonly bool[] skipNextTurn;
    private int currentPlayerIndex;

    public Board Board => board;
    public int CurrentPlayerIndex => currentPlayerIndex;
    public Player? Winner => players.FirstOrDefault(player => player.Position == board.Size);

    public Game(string firstPlayer, string secondPlayer)
        : this(new GameSave
        {
            Players = [new Player(firstPlayer), new Player(secondPlayer)],
            CurrentPlayerIndex = 0,
            SkipNextTurn = [false, false]
        }) { }

    public Game(GameSave save)
    {
        ArgumentNullException.ThrowIfNull(save);
        if (save.Players is not { Count: 2 } || save.SkipNextTurn is not { Count: 2 }
            || save.CurrentPlayerIndex is < 0 or > 1
            || save.Players.Any(p => p is null || string.IsNullOrWhiteSpace(p.Name)
                || p.Position < 0 || p.Position > board.Size)
            || save.Players.Count(p => p.Position == board.Size) > 1)
            throw new InvalidDataException("Сохранение не содержит корректного состояния партии.");

        players = save.Players.Select(p => new Player(p.Name) { Position = p.Position }).ToList();
        currentPlayerIndex = save.CurrentPlayerIndex;
        skipNextTurn = save.SkipNextTurn.ToArray();
    }

    /// <summary>Снимок партии в том же формате JSON, что и в ЛР3.</summary>
    public GameSave CreateSave() => new()
    {
        Players = players.Select(p => new Player(p.Name) { Position = p.Position }).ToList(),
        CurrentPlayerIndex = currentPlayerIndex,
        SkipNextTurn = new List<bool>(skipNextTurn)
    };

    /// <summary>Выполняет ход. Переданное значение кубика используется в воспроизводимых тестах.</summary>
    public TurnResult TakeTurn(int? fixedRoll = null)
    {
        if (Winner is not null)
            throw new InvalidOperationException("Партия завершена.");
        if (fixedRoll is < 1 or > 6)
            throw new ArgumentOutOfRangeException(nameof(fixedRoll));

        int index = currentPlayerIndex;
        Player player = players[index];
        int start = player.Position;
        TurnResult Complete(int? roll, int? landed, TurnOutcome outcome, int effect = 0)
        {
            if (outcome != TurnOutcome.Victory)
                currentPlayerIndex = (currentPlayerIndex + 1) % players.Count;
            return new TurnResult(player.Name, start, roll, landed, player.Position, outcome, effect);
        }

        if (skipNextTurn[index])
        {
            skipNextTurn[index] = false;
            return Complete(null, null, TurnOutcome.Skipped);
        }

        int roll = fixedRoll ?? dice.Roll();
        int landed = start + roll;
        if (landed > board.Size)
            return Complete(roll, null, TurnOutcome.Overshoot);

        player.Move(roll);
        if (landed == board.Size)
            return Complete(roll, landed, TurnOutcome.Victory);

        Cell cell = board.GetCell(landed);
        switch (cell.Type)
        {
            case CellType.Bonus:
                MovePlayer(player, cell.Effect);
                return Complete(roll, landed, TurnOutcome.Bonus, cell.Effect);
            case CellType.Penalty:
                MovePlayer(player, -cell.Effect);
                return Complete(roll, landed, TurnOutcome.Penalty, -cell.Effect);
            case CellType.SkipTurn:
                skipNextTurn[index] = true;
                return Complete(roll, landed, TurnOutcome.MarkedToSkip);
            default:
                return Complete(roll, landed, TurnOutcome.Normal);
        }
    }

    private void MovePlayer(Player player, int steps)
    {
        int position = Math.Clamp(player.Position + steps, 0, board.Size - 1);
        player.Move(position - player.Position);
    }

    /// <summary>Консольная оболочка той же логики, сохранённая для совместимости с ЛР3.</summary>
    public void MakeTurn()
    {
        Console.WriteLine("\nХод игрока: " + players[currentPlayerIndex].Name);
        ShowBoard();
        if (!skipNextTurn[currentPlayerIndex])
        {
            Console.WriteLine("Нажмите Enter, чтобы бросить кубик.");
            Console.ReadLine();
        }

        TurnResult turn = TakeTurn();
        if (turn.Roll is int roll)
            Console.WriteLine("Выпало на кубике: " + roll);
        Console.WriteLine(turn.Description);
        Console.WriteLine("\nПоложение игроков:");
        foreach (Player player in players)
            Console.WriteLine($"{player.Name}: клетка {player.Position}");
        if (Winner is not null)
            ShowBoard();
    }

    private void ShowBoard()
    {
        Console.WriteLine("\n========== ИГРОВОЕ ПОЛЕ ==========");
        for (int i = 1; i <= board.Size; i++)
        {
            string marks = string.Join("", players.Select((p, index) => (p, index))
                .Where(x => x.p.Position == i).Select(x => x.index == 0 ? "Д" : "А"));
            Console.Write($"[{(marks.Length == 0 ? i.ToString("00") : marks.PadLeft(2))}]");
            if (i % 10 == 0)
                Console.WriteLine();
        }
        Console.WriteLine($"Д - {players[0].Name} | А - {players[1].Name}");
    }
}
