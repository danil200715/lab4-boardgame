using System.Text.Json;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Interactivity;
using BoardGame.Logic;
using BoardGame.Models;
using BoardGame.Services;

namespace BoardGame.Desktop;

/// <summary>Отображает состояние партии и обрабатывает команды интерфейса.</summary>
public partial class MainWindow : Window
{
    private static readonly IBrush Ink = Paint("#EDF3FA");
    private static readonly IBrush Muted = Paint("#B0BED0");
    private static readonly IBrush SubtleStroke = Paint("#34465C");
    private static readonly IBrush Teal = Paint("#67E5CB");
    private static readonly IBrush Apricot = Paint("#FFBA81");
    private static readonly IBrush Alert = Paint("#FDB9AC");
    private static readonly IBrush OnLight = Paint("#102622");
    private readonly SaveService saveService = new();
    private const int LogLimit = 12;
    private Game game = new("Данил", "Алексей");
    private int? lastRoll;

    public MainWindow()
    {
        InitializeComponent();
        BuildLegend();
        AddLog("Новая партия", "Данил и Алексей начинают на клетке 0.", Teal);
        Refresh();
    }

    private void NewGame(object? sender, RoutedEventArgs e)
    {
        game = new Game("Данил", "Алексей");
        lastRoll = null;
        LogBox.Children.Clear();
        AddLog("Новая партия", "Данил и Алексей начинают на клетке 0.", Teal);
        SetStatus("Новая партия. Автосохранение сработает после первого хода.");
        Refresh();
    }

    private void PlayTurn(object? sender, RoutedEventArgs e)
    {
        if (game.Winner is not null)
            return;

        TurnResult turn = game.TakeTurn();
        lastRoll = turn.Roll;
        string heading = turn.Outcome switch
        {
            TurnOutcome.Bonus => "Бонус",
            TurnOutcome.Penalty => "Штраф",
            TurnOutcome.MarkedToSkip => "Клетка пропуска",
            TurnOutcome.Skipped => "Пропуск хода",
            TurnOutcome.Overshoot => "Перебор",
            TurnOutcome.Victory => "Победа",
            _ => "Ход"
        };
        string roll = turn.Roll is int value ? $" · кубик {value}" : "";
        IBrush highlight = turn.Outcome is TurnOutcome.Bonus or TurnOutcome.Victory ? Teal
            : turn.Outcome is TurnOutcome.Penalty or TurnOutcome.Overshoot ? Apricot : Ink;
        AddLog($"{heading}: {turn.PlayerName}{roll}", turn.Description, highlight);
        WriteSave("Ход автоматически сохранён в savegame.json.");
        Refresh();
    }

    private void SaveGame(object? sender, RoutedEventArgs e)
    {
        if (WriteSave("Партия сохранена вручную в savegame.json."))
            AddLog("Сохранение на диск", "Позиции, очередь и отметки пропуска записаны.", Teal);
    }

    private void LoadGame(object? sender, RoutedEventArgs e)
    {
        try
        {
            GameSave? data = saveService.Load();
            if (data is null)
            {
                SetStatus("Файл savegame.json не найден.", true);
                AddLog("Нет сохранения", "Сыграйте ход или нажмите «Сохранить».", Alert);
                return;
            }

            // Сначала проверяем файл, чтобы не потерять текущую партию при ошибке.
            Game loaded = new(data);
            game = loaded;
            lastRoll = null;
            LogBox.Children.Clear();
            AddLog("Партия загружена из savegame.json",
                $"Позиции: {data.Players[0].Name} — {data.Players[0].Position}, "
                + $"{data.Players[1].Name} — {data.Players[1].Position}.", Teal);
            SetStatus("Сохранение загружено. Позиции игроков и порядок хода восстановлены.");
            Refresh();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException or InvalidDataException)
        {
            SetStatus("Не удалось загрузить сохранение. Текущая партия не изменена.", true);
            AddLog("Ошибка загрузки", "Проверьте доступ и содержимое файла savegame.json.", Alert);
        }
    }

    private bool WriteSave(string success)
    {
        try
        {
            saveService.Save(game.CreateSave());
            SetStatus(success);
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            SetStatus("Не удалось записать savegame.json. Проверьте права на запись.", true);
            AddLog("Ошибка сохранения", "Продолжить игру можно, но состояние не записано.", Alert);
            return false;
        }
    }

    private void Refresh()
    {
        GameSave current = game.CreateSave();
        Player? winner = game.Winner;
        int active = current.CurrentPlayerIndex;
        TurnLabel.Text = winner is null ? "СЕЙЧАС ХОДИТ" : "ПОБЕДИТЕЛЬ";
        TurnName.Text = winner?.Name ?? current.Players[active].Name;
        TurnName.Foreground = PlayerColor(winner is null ? active : current.Players.FindIndex(p => p.Position == game.Board.Size));
        RollButton.IsEnabled = winner is null;
        RollButton.Content = winner is not null ? "Партия завершена"
            : current.SkipNextTurn[active] ? "Пропустить ход" : "Бросить кубик";

        PlayersBox.Children.Clear();
        for (int i = 0; i < current.Players.Count; i++)
            PlayersBox.Children.Add(PlayerRow(current.Players[i], current.SkipNextTurn[i], i, winner is null && i == active));

        StartTokens.Children.Clear();
        for (int i = 0; i < current.Players.Count; i++)
            if (current.Players[i].Position == 0)
                StartTokens.Children.Add(Token(current.Players[i], i));

        BoardGrid.Children.Clear();
        for (int row = 0; row < 5; row++)
        {
            for (int col = 0; col < 6; col++)
            {
                int n = row * 6 + (row % 2 == 0 ? col + 1 : 6 - col);
                BoardGrid.Children.Add(BuildCell(game.Board.GetCell(n), current.Players));
            }
        }

        DrawDie();
    }

    private static Border PlayerRow(Player player, bool skip, int index, bool active)
    {
        var line = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*,Auto"), ColumnSpacing = 7 };
        Control chip = Token(player, index);
        line.Children.Add(chip);
        var name = Label(player.Name, 12, Ink, FontWeight.SemiBold);
        name.VerticalAlignment = VerticalAlignment.Center;
        name.TextTrimming = TextTrimming.CharacterEllipsis;
        line.Children.Add(name);
        Grid.SetColumn(name, 1);
        var position = Label($"клетка {player.Position:00}" + (skip ? " · пропуск" : ""), 11, Muted);
        position.VerticalAlignment = VerticalAlignment.Center;
        line.Children.Add(position);
        Grid.SetColumn(position, 2);
        return new Border
        {
            Background = Paint(active ? "#254153" : "#1C2A3D"),
            BorderBrush = active ? PlayerColor(index) : SubtleStroke,
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(8),
            Padding = new Thickness(7, 4),
            Child = line
        };
    }

    private Border BuildCell(Cell cell, IReadOnlyList<Player> players)
    {
        bool finish = cell.Number == game.Board.Size;
        (string fill, string stroke, string accent, string caption) = finish
            ? ("#4A3526", "#AB825B", "#FFD0A4", "ФИНИШ")
            : cell.Type switch
            {
                CellType.Bonus => ("#1E3D38", "#467E6E", "#9CE9CC", $"Бонус +{cell.Effect}"),
                CellType.Penalty => ("#412D39", "#83596A", "#FFD0DC", $"Штраф −{cell.Effect}"),
                CellType.SkipTurn => ("#3B3550", "#786695", "#DED2FB", "Пропуск"),
                _ => ("#213044", "#34465C", "#EDF3FA", "")
            };

        var grid = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto"), RowDefinitions = new RowDefinitions("Auto,*") };
        var num = Label(cell.Number.ToString("00"), 18, Paint(accent), FontWeight.Bold);
        grid.Children.Add(num);
        if (!finish)
        {
            string arrow = cell.Number % 6 == 0 ? "↓" : ((cell.Number - 1) / 6) % 2 == 0 ? "→" : "←";
            var direction = Label(arrow, 12, Muted);
            direction.HorizontalAlignment = HorizontalAlignment.Right;
            direction.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(direction, 1);
            grid.Children.Add(direction);
        }

        var cap = Label(caption, 11, Paint(accent), FontWeight.SemiBold);
        cap.VerticalAlignment = VerticalAlignment.Bottom;
        cap.TextTrimming = TextTrimming.CharacterEllipsis;
        Grid.SetColumnSpan(cap, 2);
        Grid.SetRow(cap, 1);
        grid.Children.Add(cap);

        var tokens = new StackPanel
        {
            Orientation = Orientation.Horizontal, Spacing = 3,
            HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Top,
            Margin = new Thickness(4, 0, 0, 0)
        };
        for (int i = 0; i < players.Count; i++)
            if (players[i].Position == cell.Number)
                tokens.Children.Add(Token(players[i], i));
        // Фишки занимают отдельную часть клетки: они не заменяют номер.
        if (tokens.Children.Count > 0)
        {
            Grid.SetRow(tokens, 1);
            Grid.SetColumnSpan(tokens, 2);
            grid.Children.Add(tokens);
        }

        var result = new Border
        {
            Background = Paint(fill), BorderBrush = Paint(stroke), BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(8), Padding = new Thickness(8, 5), Margin = new Thickness(2),
            Child = grid
        };
        ToolTip.SetTip(result, finish ? "Финиш: требуется точный бросок."
            : caption.Length == 0 ? $"Клетка {cell.Number}: обычная"
            : $"Клетка {cell.Number}: {caption}");
        return result;
    }

    private void DrawDie()
    {
        DieFace.Children.Clear();
        DieValue.Text = lastRoll is int n ? n.ToString() : "Без броска";
        if (lastRoll is null)
        {
            var empty = Label("—", 17, Muted, FontWeight.Bold);
            Canvas.SetLeft(empty, 12);
            Canvas.SetTop(empty, 8);
            DieFace.Children.Add(empty);
            return;
        }

        (int X, int Y)[] coordinates = lastRoll.Value switch
        {
            1 => [(20, 20)],
            2 => [(10, 10), (30, 30)],
            3 => [(10, 10), (20, 20), (30, 30)],
            4 => [(10, 10), (30, 10), (10, 30), (30, 30)],
            5 => [(10, 10), (30, 10), (20, 20), (10, 30), (30, 30)],
            6 => [(10, 10), (30, 10), (10, 20), (30, 20), (10, 30), (30, 30)],
            _ => []
        };
        foreach ((int x, int y) in coordinates)
        {
            var point = new Ellipse { Width = 6, Height = 6, Fill = Teal };
            Canvas.SetLeft(point, x - 3);
            Canvas.SetTop(point, y - 3);
            DieFace.Children.Add(point);
        }
    }

    private void BuildLegend()
    {
        foreach ((string text, string color) in new (string, string)[]
        {
            ("Бонус", "#9CE9CC"), ("Штраф", "#FFD0DC"),
            ("Пропуск хода", "#DED2FB"), ("Финиш", "#FFD0A4")
        })
        {
            IBrush brush = Paint(color);
            var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 5, Margin = new Thickness(0, 0, 14, 0) };
            row.Children.Add(new Ellipse { Fill = brush, Width = 7, Height = 7, VerticalAlignment = VerticalAlignment.Center });
            row.Children.Add(Label(text, 11, brush));
            Legend.Children.Add(row);
        }
    }

    private void AddLog(string title, string detail, IBrush accent)
    {
        var caption = Label(title, 12, accent, FontWeight.Bold);
        caption.TextWrapping = TextWrapping.Wrap;
        var body = Label(detail, 12, Muted);
        body.TextWrapping = TextWrapping.Wrap;
        var line = new StackPanel { Spacing = 2, Children = { caption, body } };
        LogBox.Children.Insert(0, new Border
        {
            Background = Paint("#202F42"), CornerRadius = new CornerRadius(7),
            Padding = new Thickness(8, 6), Child = line
        });
        if (LogBox.Children.Count > LogLimit)
            LogBox.Children.RemoveAt(LogBox.Children.Count - 1);
    }

    private void SetStatus(string text, bool error = false)
    {
        StatusText.Text = text;
        StatusLight.Background = error ? Alert : Teal;
    }

    private static IBrush Paint(string hex) => new SolidColorBrush(Color.Parse(hex));
    private static IBrush PlayerColor(int index) => index == 0 ? Teal : Apricot;

    private static TextBlock Label(string text, double size, IBrush color, FontWeight? weight = null)
        => new() { Text = text, FontSize = size, Foreground = color, FontWeight = weight ?? FontWeight.Normal };

    private static Border Token(Player player, int index)
    {
        var label = Label(player.Name[..1].ToUpperInvariant(), 11, OnLight, FontWeight.Bold);
        label.HorizontalAlignment = HorizontalAlignment.Center;
        label.VerticalAlignment = VerticalAlignment.Center;
        var mark = new Border
        {
            Width = 20, Height = 20, CornerRadius = new CornerRadius(10),
            Background = PlayerColor(index), Child = label
        };
        ToolTip.SetTip(mark, player.Name);
        return mark;
    }
}
