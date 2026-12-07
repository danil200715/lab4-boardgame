namespace BoardGame.Logic;

/// <summary>Событие, которое произошло в ходе игрока.</summary>
public enum TurnOutcome
{
    Normal, Bonus, Penalty, MarkedToSkip, Skipped, Overshoot, Victory
}

/// <summary>Результат хода для консоли, графического интерфейса и тестов.</summary>
public sealed record TurnResult(
    string PlayerName, int Start, int? Roll, int? Landed, int End, TurnOutcome Outcome, int Effect)
{
    public string Description => Outcome switch
    {
        TurnOutcome.Bonus => $"Бонус: клетка {Landed} дает +{Effect}. Итог: клетка {End}.",
        TurnOutcome.Penalty => $"Штраф: клетка {Landed} дает {Effect}. Итог: клетка {End}.",
        TurnOutcome.MarkedToSkip => $"Клетка {Landed}: следующий ход игрока будет пропущен.",
        TurnOutcome.Skipped => "Пропуск хода. Позиция не изменилась.",
        TurnOutcome.Overshoot => "Для финиша нужно точное число. Позиция не изменилась.",
        TurnOutcome.Victory => $"{PlayerName} выиграл! Достигнута клетка {End}.",
        _ => $"Переход с клетки {Start} на клетку {End}."
    };
}
