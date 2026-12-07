
namespace BoardGame.Models
{
    /// <summary>
    /// Представляет игрока в настольной игре.
    /// </summary>
    public class Player
    {
        public string Name { get; set; }

        public int Position { get; set; }

        public Player(string name)
        {
            Name = name;
            Position = 0;
        }

        /// <summary>
        /// Перемещает игрока на указанное количество клеток.
        /// </summary>
        public void Move(int steps)
        {
            Position += steps;
        }
    }
}
