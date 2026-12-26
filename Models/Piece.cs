namespace Co_Tuong_Co_Up.Models;

public class Piece
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public PieceSide Side { get; set; }
    public int File { get; set; }
    public int Rank { get; set; }
    public bool Selected { get; set; }
}
