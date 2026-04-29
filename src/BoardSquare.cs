namespace Chessbot
{
    public struct BoardSquare
    {
	public byte Position { get; private set; }

	public BoardSquare(int column, int row)
	{
	    Position = (byte)(row * 8 + column);
	}

	public BoardSquare(byte position)
	{
	    Position = position;
	}

	public BoardSquare(string square)
	{
	    if (square.Length != 2)
	    {
		throw new ArgumentException("Invalid square format. Expected format: 'e4'");
	    }

	    char fileChar = square[0];
	    char rankChar = square[1];

	    if (fileChar < 'a' || fileChar > 'h' || rankChar < '1' || rankChar > '8')
	    {
		throw new ArgumentException("Invalid square format. File must be between 'a' and 'h', and rank must be between '1' and '8'.");
	    }

	    int file = fileChar - 'a';
	    int rank = rankChar - '1';

	    Position = (byte)(rank * 8 + file);
	}

	public int File
	{
	    get { return Position % 8; }
	}

	public int Rank
	{
	    get { return Position / 8; }
	}

	public override string ToString()
	{
	    char fileChar = (char)('a' + File);
	    char rankChar = (char)('1' + Rank);
	    return $"{fileChar}{rankChar}";
	}
    }
}
