namespace Chessbot
{
    public struct Piece
    {
	public PieceType Type { get; private set; }
	public bool IsWhite { get; private set; }

	public Piece(PieceType type, bool isWhite)
	{
	    Type = type;
	    IsWhite = isWhite;
	}

	public override string ToString()
	{
	    string color = IsWhite ? "White" : "Black";
	    return $"{color} {Type}";
	}
    }
}
