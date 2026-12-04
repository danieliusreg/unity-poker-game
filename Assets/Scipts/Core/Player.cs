using System;
using System.Collections.Generic;
using System.Linq;

public class Player : PlayerBase
{

    public Player()
    {
        Chips = 1000;
        CurrentBet = 0;
        IsFolded = false;
    }

    public void AddCard(params Card[] cards)
    {
        Hand.AddRange(cards);
    }

    public void ResetForNewRound()
    {
        Hand.Clear();
        CurrentBet = 0;
        IsFolded = false;
    }
}