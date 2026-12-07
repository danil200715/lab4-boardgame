
namespace BoardGame.Models
{
    /// <summary>
    /// Тип клетки игрового поля.
    /// </summary>
    public enum CellType
    {
        Normal,
        Bonus,
        Penalty,
        SkipTurn
    }

    /// <summary>
    /// Представляет одну клетку игрового поля.
    /// </summary>
    public class Cell
    {
        public int Number { get; set; }

        public CellType Type { get; set; }

        public int Effect { get; set; }

        public Cell(int number, CellType type, int effect = 0)
        {
            Number = number;
            Type = type;
            Effect = effect;
        }
    }
}
