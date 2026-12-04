public class GameResult<T> where T : PlayerBase
{
    public bool IsWin { get; }
    public bool IsTie { get; }
    public T Winner { get; }
    public string Message { get; }
    public int PotAwarded { get; }
    public HandRank WinningRank { get; }

    private GameResult(bool isWin, bool isTie, T winner, string message, int potAwarded, HandRank winningRank)
    {
        IsWin       = isWin;
        IsTie       = isTie;
        Winner      = winner;
        Message     = message;
        PotAwarded  = potAwarded;
        WinningRank = winningRank;
    }

    
    public static GameResult<T> Win(T winner, int pot, HandRank rank) =>
        new GameResult<T>(true, false, winner, $"Laimėjo su: {rank.ToLithuanian()}!", pot, rank);

    public static GameResult<T> Tie() =>
        new GameResult<T>(false, true, null, "Lygiosios! Puodas padalintas.", 0, HandRank.HighCard);

    public override string ToString() => Message;
}