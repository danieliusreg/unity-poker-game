


public class PokerException : System.Exception
{
    public PokerException(string message) : base(message) { }
    public PokerException(string message, System.Exception inner) : base(message, inner) { }
}


public class EmptyDeckException : PokerException
{
    public EmptyDeckException() 
        : base("Kaladė tuščia — nėra kortų.") { }

    public EmptyDeckException(string message) 
        : base(message) { }
}


public class InvalidBetException : PokerException
{
    public int AttemptedAmount { get; }
    public int AvailableChips { get; }

    public InvalidBetException(int attempted, int available)
        : base($"Negalimas statymas: bandyta statyti {attempted}, bet turima tik {available}.")
    {
        AttemptedAmount = attempted;
        AvailableChips = available;
    }
}


public class InvalidHandException : PokerException
{
    public int CardCount { get; }

    public InvalidHandException(int cardCount)
        : base($"Neteisinga ranka: turi būti 5 kortos, bet gauta {cardCount}.")
    {
        CardCount = cardCount;
    }
}

public class RoundNotStartedException : PokerException
{
    public RoundNotStartedException()
        : base("Raundas nepradėtas — negalima atlikti veiksmo.") { }
}