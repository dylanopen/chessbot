namespace Chessbot
{
    public class Board
    {
	public Bitboard WhitePawns { get; private set; }
	public Bitboard WhiteKnights { get; private set; }
	public Bitboard WhiteBishops { get; private set; }
	public Bitboard WhiteRooks { get; private set; }
	public Bitboard WhiteQueens { get; private set; }
	public Bitboard WhiteKing { get; private set; }

	public Bitboard BlackPawns { get; private set; }
	public Bitboard BlackKnights { get; private set; }
	public Bitboard BlackBishops { get; private set; }
	public Bitboard BlackRooks { get; private set; }
	public Bitboard BlackQueens { get; private set; }
	public Bitboard BlackKing { get; private set; }

	public Bitboard WhitePieces { get; private set; }
	public Bitboard BlackPieces { get; private set; }
	public Bitboard OccupiedSquares { get; private set; }

	public Board()
	{
	    WhitePawns = new Bitboard(0x000000000000FF00);
	    WhiteKnights = new Bitboard(0x0000000000000042);
	    WhiteBishops = new Bitboard(0x0000000000000024);
	    WhiteRooks = new Bitboard(0x0);
	    WhiteQueens = new Bitboard(0x0000000000000008);
	    WhiteKing = new Bitboard(0x0000000000000010);

	    BlackPawns = new Bitboard(0x00FF000000000000);
	    BlackKnights = new Bitboard(0x4200000000000000);
	    BlackBishops = new Bitboard(0x2400000000000000);
	    BlackRooks = new Bitboard(0x0000000004000000);
	    BlackQueens = new Bitboard(0x0800000000000000);
	    BlackKing = new Bitboard(0x1000000000000000);

	    UpdateBitboards();
	}

	public void UpdateBitboards()
	{
	    WhitePieces = new Bitboard(WhitePawns.GetBoard() | WhiteKnights.GetBoard() | WhiteBishops.GetBoard() | WhiteRooks.GetBoard() | WhiteQueens.GetBoard() | WhiteKing.GetBoard());
	    BlackPieces = new Bitboard(BlackPawns.GetBoard() | BlackKnights.GetBoard() | BlackBishops.GetBoard() | BlackRooks.GetBoard() | BlackQueens.GetBoard() | BlackKing.GetBoard());
	    OccupiedSquares = new Bitboard(WhitePieces.GetBoard() | BlackPieces.GetBoard());
	}

	override public String ToString()
	{
	    String boardString = "";
	    boardString += "    a b c d e f g h\n";
	    boardString += "  +-----------------+\n";
	    for (int rank = 7; rank >= 0; rank--)
	    {		
		boardString += (rank + 1) + " | ";
		for (int file = 0; file < 8; file++)
		{
		    int position = rank * 8 + file;
		    char pieceChar = '.';

		    if (WhitePawns.IsBitSet(position)) pieceChar = 'P';
		    else if (WhiteKnights.IsBitSet(position)) pieceChar = 'N';
		    else if (WhiteBishops.IsBitSet(position)) pieceChar = 'B';
		    else if (WhiteRooks.IsBitSet(position)) pieceChar = 'R';
		    else if (WhiteQueens.IsBitSet(position)) pieceChar = 'Q';
		    else if (WhiteKing.IsBitSet(position)) pieceChar = 'K';
		    else if (BlackPawns.IsBitSet(position)) pieceChar = 'p';
		    else if (BlackKnights.IsBitSet(position)) pieceChar = 'n';
		    else if (BlackBishops.IsBitSet(position)) pieceChar = 'b';
		    else if (BlackRooks.IsBitSet(position)) pieceChar = 'r';
		    else if (BlackQueens.IsBitSet(position)) pieceChar = 'q';
		    else if (BlackKing.IsBitSet(position)) pieceChar = 'k';

		    boardString += pieceChar + " ";
		}
		boardString += "| " + (rank + 1) + "\n";
	    }
	    boardString += "  +-----------------+\n";
	    boardString += "    a b c d e f g h\n";
	    return boardString;
	}

	public Piece GetPieceAt(BoardSquare square)
	{
	    if (WhitePawns.IsBitSet(square.Position)) return new Piece(PieceType.Pawn, true);
	    else if (WhiteKnights.IsBitSet(square.Position)) return new Piece(PieceType.Knight, true);
	    else if (WhiteBishops.IsBitSet(square.Position)) return new Piece(PieceType.Bishop, true);
	    else if (WhiteRooks.IsBitSet(square.Position)) return new Piece(PieceType.Rook, true);
	    else if (WhiteQueens.IsBitSet(square.Position)) return new Piece(PieceType.Queen, true);
	    else if (WhiteKing.IsBitSet(square.Position)) return new Piece(PieceType.King, true);
	    else if (BlackPawns.IsBitSet(square.Position)) return new Piece(PieceType.Pawn, false);
	    else if (BlackKnights.IsBitSet(square.Position)) return new Piece(PieceType.Knight, false);
	    else if (BlackBishops.IsBitSet(square.Position)) return new Piece(PieceType.Bishop, false);
	    else if (BlackRooks.IsBitSet(square.Position)) return new Piece(PieceType.Rook, false);
	    else if (BlackQueens.IsBitSet(square.Position)) return new Piece(PieceType.Queen, false);
	    else if (BlackKing.IsBitSet(square.Position)) return new Piece(PieceType.King, false);
	    else return new Piece(PieceType.None, false);
	}

	public bool IsOccupied(BoardSquare square)
	{
	    return OccupiedSquares.IsBitSet(square.Position);
	}

	public bool IsColour(BoardSquare square, bool matchWhite)
	{
	    if (matchWhite)
	    {
		return WhitePieces.IsBitSet(square.Position);
	    }
	    else
	    {
		return BlackPieces.IsBitSet(square.Position);
	    }
	}
    }
}
