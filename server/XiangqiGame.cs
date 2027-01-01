namespace Co_Tuong_Co_Up.Server;

public class Piece
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int Side { get; set; }
    public int File { get; set; }
    public int Rank { get; set; }
}

public class MoveTarget
{
    public int File { get; set; }
    public int Rank { get; set; }
}

public class ValidMovesResponse
{
    public List<MoveTarget> ValidMoves { get; set; } = new();
}

public class SelectRequest
{
    public string PieceId { get; set; } = string.Empty;
}

public class MoveRequest
{
    public string PieceId { get; set; } = string.Empty;
    public int TargetFile { get; set; }
    public int TargetRank { get; set; }
}

public class GameState
{
    public List<Piece> Pieces { get; set; } = new();
    public int CurrentSide { get; set; }
    public string? GameOverMessage { get; set; }
}

public class XiangqiGame
{
    public const int Red = 0;
    public const int Black = 1;

    public List<Piece> Pieces { get; } = new();
    public int CurrentSide { get; set; } = Red;
    public string? GameOverMessage { get; set; }

    public XiangqiGame()
    {
        Initialize();
    }

    public GameState GetState() => new GameState
    {
        Pieces = Pieces.Select(p => new Piece { Id = p.Id, Name = p.Name, Side = p.Side, File = p.File, Rank = p.Rank }).ToList(),
        CurrentSide = CurrentSide,
        GameOverMessage = GameOverMessage
    };

    public void Reset()
    {
        Pieces.Clear();
        Initialize();
        CurrentSide = Red;
        GameOverMessage = null;
    }

    public List<MoveTarget> GetValidMoves(string pieceId)
    {
        var piece = Pieces.FirstOrDefault(p => p.Id == pieceId);
        if (piece is null) return new List<MoveTarget>();

        var moves = new List<(int File, int Rank)>();
        switch (piece.Name)
        {
            case "車": AddChariotMoves(piece, moves); break;
            case "馬": AddHorseMoves(piece, moves); break;
            case "象": AddElephantMoves(piece, moves); break;
            case "仕": AddAdvisorMoves(piece, moves); break;
            case "將": case "帥": AddGeneralMoves(piece, moves); break;
            case "砲": AddCannonMoves(piece, moves); break;
            case "卒": case "兵": AddSoldierMoves(piece, moves); break;
        }

        var valid = moves.Where(m => !WouldGeneralsFace(piece, m.File, m.Rank)).ToList();
        return valid.Select(m => new MoveTarget { File = m.File, Rank = m.Rank }).ToList();
    }

    public bool TryMove(string pieceId, int targetFile, int targetRank)
    {
        var piece = Pieces.FirstOrDefault(p => p.Id == pieceId);
        if (piece is null || piece.Side != CurrentSide) return false;
        if (!GetValidMoves(pieceId).Any(m => m.File == targetFile && m.Rank == targetRank)) return false;

        var captured = Pieces.FirstOrDefault(p => p.File == targetFile && p.Rank == targetRank);
        if (captured is not null)
        {
            Pieces.Remove(captured);
            if (captured.Name == "將" || captured.Name == "帥")
            {
                var winner = piece.Side == Red ? "Đỏ" : "Đen";
                GameOverMessage = $"{winner} thắng! Quân {(captured.Name == "將" ? "帥" : "將")} đã bị bắt.";
                return true;
            }
        }

        piece.File = targetFile;
        piece.Rank = targetRank;
        CurrentSide = CurrentSide == Red ? Black : Red;
        return true;
    }

    private void Initialize()
    {
        var id = 0;
        string NextId() => $"p{id++}";

        var blackBack = new[] { "車", "馬", "象", "仕", "將", "仕", "象", "馬", "車" };
        for (int f = 0; f < 9; f++)
        {
            Pieces.Add(new Piece { Id = NextId(), Name = blackBack[f], Side = Black, File = f, Rank = 0 });
        }
        Pieces.Add(new Piece { Id = NextId(), Name = "砲", Side = Black, File = 1, Rank = 2 });
        Pieces.Add(new Piece { Id = NextId(), Name = "砲", Side = Black, File = 7, Rank = 2 });
        foreach (int f in new[] { 0, 2, 4, 6, 8 })
        {
            Pieces.Add(new Piece { Id = NextId(), Name = "卒", Side = Black, File = f, Rank = 3 });
        }

        foreach (int f in new[] { 0, 2, 4, 6, 8 })
        {
            Pieces.Add(new Piece { Id = NextId(), Name = "兵", Side = Red, File = f, Rank = 6 });
        }
        Pieces.Add(new Piece { Id = NextId(), Name = "砲", Side = Red, File = 1, Rank = 7 });
        Pieces.Add(new Piece { Id = NextId(), Name = "砲", Side = Red, File = 7, Rank = 7 });
        var redBack = new[] { "車", "馬", "象", "仕", "帥", "仕", "象", "馬", "車" };
        for (int f = 0; f < 9; f++)
        {
            Pieces.Add(new Piece { Id = NextId(), Name = redBack[f], Side = Red, File = f, Rank = 9 });
        }
    }

    private Piece? GetPieceAt(int file, int rank) => Pieces.FirstOrDefault(p => p.File == file && p.Rank == rank);

    private bool IsInBounds(int file, int rank) => file >= 0 && file <= 8 && rank >= 0 && rank <= 9;

    private void AddChariotMoves(Piece piece, List<(int File, int Rank)> moves)
    {
        int[][] dirs = { new[] { 0, 1 }, new[] { 0, -1 }, new[] { 1, 0 }, new[] { -1, 0 } };
        foreach (var dir in dirs)
        {
            int f = piece.File + dir[0], r = piece.Rank + dir[1];
            while (IsInBounds(f, r))
            {
                var p = GetPieceAt(f, r);
                if (p == null) moves.Add((f, r));
                else
                {
                    if (p.Side != piece.Side) moves.Add((f, r));
                    break;
                }
                f += dir[0]; r += dir[1];
            }
        }
    }

    private void AddHorseMoves(Piece piece, List<(int File, int Rank)> moves)
    {
        var offsets = new[] { (2, 1), (2, -1), (-2, 1), (-2, -1), (1, 2), (1, -2), (-1, 2), (-1, -2) };
        var legs = new[] { (1, 0), (1, 0), (-1, 0), (-1, 0), (0, 1), (0, -1), (0, 1), (0, -1) };

        for (int i = 0; i < offsets.Length; i++)
        {
            int tf = piece.File + offsets[i].Item1, tr = piece.Rank + offsets[i].Item2;
            int lf = piece.File + legs[i].Item1, lr = piece.Rank + legs[i].Item2;
            if (!IsInBounds(tf, tr) || !IsInBounds(lf, lr)) continue;
            if (GetPieceAt(lf, lr) is not null) continue;

            var p = GetPieceAt(tf, tr);
            if (p is null) moves.Add((tf, tr));
            else if (p.Side != piece.Side) moves.Add((tf, tr));
        }
    }

    private void AddElephantMoves(Piece piece, List<(int File, int Rank)> moves)
    {
        int riverLimit = piece.Side == Black ? 4 : 5;
        var offsets = new[] { (2, 2), (2, -2), (-2, 2), (-2, -2) };

        foreach (var (df, dr) in offsets)
        {
            int tf = piece.File + df, tr = piece.Rank + dr;
            int ef = piece.File + df / 2, er = piece.Rank + dr / 2;
            if (!IsInBounds(tf, tr)) continue;
            if (piece.Side == Black && tr > riverLimit) continue;
            if (piece.Side == Red && tr < riverLimit) continue;
            if (GetPieceAt(ef, er) is not null) continue;

            var p = GetPieceAt(tf, tr);
            if (p is null) moves.Add((tf, tr));
            else if (p.Side != piece.Side) moves.Add((tf, tr));
        }
    }

    private void AddAdvisorMoves(Piece piece, List<(int File, int Rank)> moves)
    {
        int minRank = piece.Side == Black ? 0 : 7;
        int maxRank = piece.Side == Black ? 2 : 9;
        var offsets = new[] { (1, 1), (1, -1), (-1, 1), (-1, -1) };

        foreach (var (df, dr) in offsets)
        {
            int tf = piece.File + df, tr = piece.Rank + dr;
            if (!IsInBounds(tf, tr)) continue;
            if (tf < 3 || tf > 5 || tr < minRank || tr > maxRank) continue;

            var p = GetPieceAt(tf, tr);
            if (p is null) moves.Add((tf, tr));
            else if (p.Side != piece.Side) moves.Add((tf, tr));
        }
    }

    private void AddGeneralMoves(Piece piece, List<(int File, int Rank)> moves)
    {
        int minRank = piece.Side == Black ? 0 : 7;
        int maxRank = piece.Side == Black ? 2 : 9;
        var offsets = new[] { (0, 1), (0, -1), (1, 0), (-1, 0) };

        foreach (var (df, dr) in offsets)
        {
            int tf = piece.File + df, tr = piece.Rank + dr;
            if (!IsInBounds(tf, tr)) continue;
            if (tf < 3 || tf > 5 || tr < minRank || tr > maxRank) continue;

            var p = GetPieceAt(tf, tr);
            if (p is null) moves.Add((tf, tr));
            else if (p.Side != piece.Side) moves.Add((tf, tr));
        }
    }

    private void AddCannonMoves(Piece piece, List<(int File, int Rank)> moves)
    {
        int[][] dirs = { new[] { 0, 1 }, new[] { 0, -1 }, new[] { 1, 0 }, new[] { -1, 0 } };
        foreach (var dir in dirs)
        {
            int f = piece.File + dir[0], r = piece.Rank + dir[1];

            while (IsInBounds(f, r))
            {
                var p = GetPieceAt(f, r);
                if (p != null) break;
                moves.Add((f, r));
                f += dir[0]; r += dir[1];
            }

            f = piece.File + dir[0]; r = piece.Rank + dir[1];
            bool screenFound = false;
            while (IsInBounds(f, r))
            {
                var p = GetPieceAt(f, r);
                if (!screenFound)
                {
                    if (p == null) { f += dir[0]; r += dir[1]; continue; }
                    screenFound = true;
                    f += dir[0]; r += dir[1];
                    continue;
                }
                if (p == null) { f += dir[0]; r += dir[1]; continue; }
                if (p.Side != piece.Side) moves.Add((f, r));
                break;
            }
        }
    }

    private void AddSoldierMoves(Piece piece, List<(int File, int Rank)> moves)
    {
        int forward = piece.Side == Black ? 1 : -1;
        int riverLimit = piece.Side == Black ? 5 : 4;
        bool crossed = piece.Side == Black ? piece.Rank >= riverLimit : piece.Rank <= riverLimit;

        int tf = piece.File, tr = piece.Rank + forward;
        if (IsInBounds(tf, tr))
        {
            var p = GetPieceAt(tf, tr);
            if (p is null) moves.Add((tf, tr));
            else if (p.Side != piece.Side) moves.Add((tf, tr));
        }

        if (crossed)
        {
            foreach (var df in new[] { -1, 1 })
            {
                tf = piece.File + df; tr = piece.Rank;
                if (!IsInBounds(tf, tr)) continue;
                var p = GetPieceAt(tf, tr);
                if (p is null) moves.Add((tf, tr));
                else if (p.Side != piece.Side) moves.Add((tf, tr));
            }
        }
    }

    private bool WouldGeneralsFace(Piece movingPiece, int targetFile, int targetRank)
    {
        var redGeneral = Pieces.FirstOrDefault(p => p.Name == "將" && p.Side == Red);
        var blackGeneral = Pieces.FirstOrDefault(p => p.Name == "帥" && p.Side == Black);
        if (redGeneral == null || blackGeneral == null) return false;

        int rf = redGeneral.File, rr = redGeneral.Rank;
        int bf = blackGeneral.File, br = blackGeneral.Rank;

        if (movingPiece.Id == redGeneral.Id) { rf = targetFile; rr = targetRank; }
        if (movingPiece.Id == blackGeneral.Id) { bf = targetFile; br = targetRank; }

        if (rf != bf) return false;

        var captured = GetPieceAt(targetFile, targetRank);
        int minR = Math.Min(rr, br), maxR = Math.Max(rr, br);
        for (int r = minR + 1; r < maxR; r++)
        {
            var between = GetPieceAt(rf, r);
            if (between is not null && between.Id != movingPiece.Id && between.Id != captured?.Id)
                return false;
        }
        return true;
    }
}
