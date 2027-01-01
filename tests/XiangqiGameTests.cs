using Co_Tuong_Co_Up.Server;
using Xunit;

public class XiangqiGameTests
{
    [Fact]
    public void InitialGame_Has32Pieces()
    {
        var game = new XiangqiGame();
        Assert.Equal(32, game.Pieces.Count);
    }

    [Fact]
    public void Chariot_BlockedByOwnPiece()
    {
        var game = new XiangqiGame();
        var chariot = game.Pieces.First(p => p.Name == "車" && p.Side == XiangqiGame.Black && p.File == 0 && p.Rank == 0);
        var moves = game.GetValidMoves(chariot.Id);
        Assert.Contains(moves, m => m.File == 0 && m.Rank == 1);
        Assert.Contains(moves, m => m.File == 0 && m.Rank == 2);
        Assert.DoesNotContain(moves, m => m.File == 0 && m.Rank == 3);
    }

    [Fact]
    public void Cannon_CanCaptureEnemyAfterSingleScreen()
    {
        var game = new XiangqiGame();
        game.Pieces.Add(new Piece { Id = "red_screen", Name = "兵", Side = XiangqiGame.Red, File = 1, Rank = 4 });
        game.Pieces.Add(new Piece { Id = "red_target", Name = "兵", Side = XiangqiGame.Red, File = 1, Rank = 6 });
        var cannon = game.Pieces.First(p => p.Name == "砲" && p.Side == XiangqiGame.Black && p.File == 1 && p.Rank == 2);
        var moves = game.GetValidMoves(cannon.Id);
        Assert.Contains(moves, m => m.File == 1 && m.Rank == 3);
        Assert.Contains(moves, m => m.File == 1 && m.Rank == 6);
        Assert.DoesNotContain(moves, m => m.File == 1 && m.Rank == 5);
    }

    [Fact]
    public void Soldier_BeforeRiver_OnlyForward()
    {
        var game = new XiangqiGame();
        var soldier = game.Pieces.First(p => p.Name == "兵" && p.Side == XiangqiGame.Red && p.File == 0 && p.Rank == 6);
        var moves = game.GetValidMoves(soldier.Id);
        Assert.Single(moves);
        Assert.Equal(0, moves[0].File);
        Assert.Equal(5, moves[0].Rank);
    }

    [Fact]
    public void Move_SwitchesTurn()
    {
        var game = new XiangqiGame();
        var soldier = game.Pieces.First(p => p.Name == "兵" && p.Side == XiangqiGame.Red && p.File == 0 && p.Rank == 6);
        Assert.True(game.TryMove(soldier.Id, 0, 5));
        Assert.Equal(XiangqiGame.Black, game.CurrentSide);
        Assert.False(game.TryMove(soldier.Id, 0, 4));
    }

    [Fact]
    public void TryMove_InvalidTarget_ReturnsFalse()
    {
        var game = new XiangqiGame();
        var soldier = game.Pieces.First(p => p.Name == "兵" && p.Side == XiangqiGame.Red && p.File == 0 && p.Rank == 6);
        Assert.False(game.TryMove(soldier.Id, 1, 6));
    }
}
