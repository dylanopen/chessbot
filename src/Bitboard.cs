namespace Chessbot
{
    public struct Bitboard
    {
	public ulong Bits { get; private set; }

	public Bitboard()
	{
	    Bits = 0;
	}

	public Bitboard(ulong initialBits)
	{
	    Bits = initialBits;
	}

	public void SetBit(int position)
	{
	    Bits |= (1ul << position);
	}

	public void UnsetBit(int position)
	{
	    Bits &= ~(1ul << position);
	}

	public bool IsBitSet(int position)
	{
	    return (Bits & (1ul << position)) != 0;
	}

	public ulong GetBoard()
	{
	    return Bits;
	}
    }
}
