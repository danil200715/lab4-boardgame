
using System.Collections.Generic;

namespace BoardGame.Models
{
    /// <summary>
    /// Хранит состояние игры для сохранения.
    /// </summary>
    public class GameSave
    {
        public List<Player> Players { get; set; } = new List<Player>();

        public int CurrentPlayerIndex { get; set; }

        public List<bool> SkipNextTurn { get; set; } = new List<bool>();
    }
}
