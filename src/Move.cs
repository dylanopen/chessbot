namespace Chessbot
{
    public struct Move
    {
	public BoardSquare From { get; private set; }
	public BoardSquare To { get; private set; }

	public Move(BoardSquare from, BoardSquare to)
	{
	    From = from;
	    To = to;
	}

	public Move(string move)
	{
	    if (move.Length != 4)
	    {
		throw new ArgumentException("Invalid move format. Expected format: 'e2e4'");
	    }

	    From = new BoardSquare(move.Substring(0, 2));
	    To = new BoardSquare(move.Substring(2, 2));
	}

	public static List<Move> GetMovesFromBitboard(BoardSquare from, ulong toList)
	{
	    List<Move> moves = new List<Move>();
	    for (byte i = 0; i < 64; i++)
	    {
		if ((toList & (1ul << i)) == 0) continue;
		moves.Add(new Move(from, new BoardSquare(i)));
	    }
	    return moves;
	}
    }
}
