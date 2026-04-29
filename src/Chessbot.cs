namespace Chessbot
{
    public class Chessbot
    {
	public static void Main(string[] args)
	{
	    Board board = new Board();
	    Console.WriteLine(board.ToString());

	    Search search = new Search(board);
	    foreach (Move move in search.GetPseudoLegalMoves())
	    {
		Console.WriteLine(move.ToString());
	    }
	}
    }
}
