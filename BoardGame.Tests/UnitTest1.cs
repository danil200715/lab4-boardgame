
using BoardGame.Logic;
using BoardGame.Models;
using BoardGame.Services;

namespace BoardGame.Tests
{
    public class UnitTest1
    {
        [Fact]
        public void Dice_Roll_ReturnsNumberFromOneToSix()
        {
            Dice dice = new Dice();

            int result = dice.Roll();

            Assert.InRange(result, 1, 6);
        }

        [Fact]
        public void Board_ContainsThirtyCells()
        {
            Board board = new Board();

            Assert.Equal(30, board.Size);
        }

        [Fact]
        public void Board_GetCell_ReturnsCorrectCell()
        {
            Board board = new Board();

            Cell cell = board.GetCell(5);

            Assert.Equal(CellType.Bonus, cell.Type);
            Assert.Equal(3, cell.Effect);
        }

        [Fact]
        public void Player_StartsAtPositionZero()
        {
            Player player = new Player("Данил");

            Assert.Equal(0, player.Position);
        }

        [Fact]
        public void Player_Move_ChangesPosition()
        {
            Player player = new Player("Данил");

            player.Move(5);

            Assert.Equal(5, player.Position);
        }

        [Fact]
        public void SaveService_SavesAndLoadsGame()
        {
            SaveService service = new SaveService();

            GameSave original = new GameSave
            {
                Players = new List<Player>
                {
                    new Player("Данил") { Position = 12 },
                    new Player("Алексей") { Position = 8 }
                },
                CurrentPlayerIndex = 1,
                SkipNextTurn = new List<bool> { false, true }
            };

            try
            {
                service.Save(original);

                GameSave? loaded = service.Load();

                Assert.NotNull(loaded);
                Assert.Equal(12, loaded.Players[0].Position);
                Assert.Equal(8, loaded.Players[1].Position);
                Assert.Equal(1, loaded.CurrentPlayerIndex);
                Assert.True(loaded.SkipNextTurn[1]);
            }
            finally
            {
                File.Delete("savegame.json");
            }
        }
    }
}
