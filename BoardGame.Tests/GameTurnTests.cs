using BoardGame.Logic;
using BoardGame.Models;

namespace BoardGame.Tests;

public class GameTurnTests
{
    private static Game At(int start, int other = 0, bool skip = false) => new(new GameSave
    {
        Players = [new Player("Данил") { Position = start }, new Player("Алексей") { Position = other }],
        CurrentPlayerIndex = 0,
        SkipNextTurn = [skip, false]
    });

    [Fact]
    public void NormalTurnMovesPlayerAndChangesPriority()
    {
        Game game = At(0);
        TurnResult turn = game.TakeTurn(3);
        Assert.Equal(TurnOutcome.Normal, turn.Outcome);
        Assert.Equal(3, turn.End);
        Assert.Equal(1, game.CurrentPlayerIndex);
    }

    [Theory]
    [InlineData(0, 5, 5, 8, 3, TurnOutcome.Bonus)]
    [InlineData(6, 4, 10, 8, -2, TurnOutcome.Penalty)]
    [InlineData(17, 3, 20, 24, 4, TurnOutcome.Bonus)]
    [InlineData(24, 1, 25, 22, -3, TurnOutcome.Penalty)]
    public void SpecialCellUsesOriginalEffect(int start, int roll, int cell, int end, int effect, TurnOutcome expected)
    {
        TurnResult turn = At(start).TakeTurn(roll);
        Assert.Equal(expected, turn.Outcome);
        Assert.Equal(cell, turn.Landed);
        Assert.Equal(end, turn.End);
        Assert.Equal(effect, turn.Effect);
    }

    [Fact]
    public void MissedTurnIsMarkedRestoredAndConsumed()
    {
        Game game = At(13);
        Assert.Equal(TurnOutcome.MarkedToSkip, game.TakeTurn(2).Outcome);
        game = new Game(game.CreateSave());
        game.TakeTurn(1);
        TurnResult skipped = game.TakeTurn();
        Assert.Equal(TurnOutcome.Skipped, skipped.Outcome);
        Assert.Null(skipped.Roll);
        Assert.Equal(15, skipped.End);
        Assert.False(game.CreateSave().SkipNextTurn[0]);
        Assert.Equal(1, game.CurrentPlayerIndex);
    }

    [Fact]
    public void OvershootDoesNotMovePlayer()
    {
        Game game = At(28);
        Assert.Equal(TurnOutcome.Overshoot, game.TakeTurn(3).Outcome);
        Assert.Equal(28, game.CreateSave().Players[0].Position);
        Assert.Equal(1, game.CurrentPlayerIndex);
    }

    [Fact]
    public void ExactFinishCanBeSavedAndRestored()
    {
        Game game = At(28);
        Assert.Equal(TurnOutcome.Victory, game.TakeTurn(2).Outcome);
        Assert.Equal("Данил", game.Winner!.Name);
        Game loaded = new(game.CreateSave());
        Assert.Equal(30, loaded.Winner!.Position);
        Assert.Throws<InvalidOperationException>(() => loaded.TakeTurn());
    }

    [Fact]
    public void InvalidSaveIsRejected()
    {
        Assert.Throws<InvalidDataException>(() => new Game(new GameSave()));
    }
}
