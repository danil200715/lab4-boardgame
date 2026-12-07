
namespace BoardGame.Logic
{
    /// <summary>
    /// Представляет игровой кубик.
    /// </summary>
    public class Dice
    {
        private Random random = new Random();

        /// <summary>
        /// Возвращает случайное число от 1 до 6.
        /// </summary>
        public int Roll()
        {
            return random.Next(1, 7);
        }
    }
}
