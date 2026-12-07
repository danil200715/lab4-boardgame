
using System.Collections.Generic;

namespace BoardGame.Models
{
    /// <summary>
    /// Игровое поле, состоящее из клеток.
    /// </summary>
    public class Board
    {
        public List<Cell> Cells { get; private set; }

        public int Size => Cells.Count;

        public Board()
        {
            Cells = new List<Cell>();

            for (int i = 1; i <= 30; i++)
            {
                Cells.Add(new Cell(i, CellType.Normal));
            }

            Cells[4] = new Cell(5, CellType.Bonus, 3);
            Cells[9] = new Cell(10, CellType.Penalty, 2);
            Cells[14] = new Cell(15, CellType.SkipTurn);
            Cells[19] = new Cell(20, CellType.Bonus, 4);
            Cells[24] = new Cell(25, CellType.Penalty, 3);
        }

        public Cell GetCell(int position)
        {
            return Cells[position - 1];
        }
    }
}
