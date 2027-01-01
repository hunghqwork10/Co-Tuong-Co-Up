namespace Co_Tuong_Co_Up.Models;

public class PieceDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int Side { get; set; }
    public int File { get; set; }
    public int Rank { get; set; }
}

public class MoveDto
{
    public int File { get; set; }
    public int Rank { get; set; }
}

public class GameStateDto
{
    public List<PieceDto> Pieces { get; set; } = new();
    public int CurrentSide { get; set; }
    public string? GameOverMessage { get; set; }
}

public class CreateGameResponse
{
    public string GameId { get; set; } = string.Empty;
    public GameStateDto State { get; set; } = new();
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

public class ValidMovesResponse
{
    public List<MoveDto> ValidMoves { get; set; } = new();
}
