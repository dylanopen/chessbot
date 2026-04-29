namespace Chessbot
{
    public class Search
    {
	private Board board;

	public Search(Board board)
	{
	    this.board = board;
	}

	public List<Move> GetPseudoLegalMoves()
	{
	    List<Move> pseudoLegal = new List<Move>();
	    for (byte position = 0; position < 64; position++)
	    {
		BoardSquare square = new BoardSquare(position);
		Piece piece = board.GetPieceAt(square);
		PieceType pieceType = piece.Type;
		List<Move> pieceMoves = pieceType switch
		{
		    PieceType.Rook => GetRookPseudoLegalMoves(square, piece),
		    _ => new List<Move>(),
		};
	    }
	    return pseudoLegal;
	}

	private List<Move> GetRookPseudoLegalMoves(BoardSquare square, Piece piece)
	{
	    byte position = square.Position;
	    List<Move> moves = new List<Move>();
	    ulong possibleSquares = 0;

	    // horizontal moves, we shift a full rank (8 bits, 0xff) by the file number (position % 8, which is & 0x38)
	    possibleSquares |= (0xFFUL << (position & 0x38)); 

	    // vertical moves, we shift a full file (0x0101010101010101) by the rank number (position / 8, which is >> 3)
	    possibleSquares |= (0x0101010101010101UL << (position >> 3));

	    Console.WriteLine($"{possibleSquares:B64}");

	    for (int i = 0; i < 64; i++)
	    {
		if ((possibleSquares & (1UL << i)) == 0) continue; // skip squares that aren't in the rook's movement pattern
		if (board.IsOccupied(new BoardSquare((byte)i)))
		{
		    if (board.IsColour(new BoardSquare((byte)i), !piece.IsWhite))
		    {
			// if there's an enemy piece in the way, we capture it but can't go further.
			moves.Add(new Move(square, new BoardSquare((byte)i)));
		    }
		    // stop searching in this direction if we hit any piece
		    // we can remove all the moves further in that direction:
		    // horizontal moves:
		    int dx = (i & 0x07) - (position & 0x07); // file difference
		    if (dx != 0) // if it's a horizontal move
		    {
			if (dx > 0) // if it's to the right, remove all moves to the right
			{
			    possibleSquares &= ~(0xFFUL << ((position & 0x38) + dx)); // remove all squares to the right
			}
			else // if it's to the left, remove all moves to the left
			{
			    possibleSquares &= ~(0xFFUL << ((position & 0x38) + dx)); // remove all squares to the left
			}
		    }
		    // vertical moves:
		    int dy = (i >> 3) - (position >> 3); // rank difference
		    if (dy != 0) // if it's a vertical move
		    {
			if (dy > 0) // if it's upwards, remove all moves upwards
			{
			    possibleSquares &= ~(0x0101010101010101UL << ((position >> 3) + dy)); // remove all squares upwards
			}
			else // if it's downwards, remove all moves downwards
			{
			    possibleSquares &= ~(0x0101010101010101UL << ((position >> 3) + dy)); // remove all squares downwards
			}
		    }
		    continue;
		}
	    }

	    return possibleSquares switch
	    {
		0 => new List<Move>(),
		_ => moves.Concat(Move.GetMovesFromBitboard(square, possibleSquares)).ToList(),
	    };
	}
    }
}
