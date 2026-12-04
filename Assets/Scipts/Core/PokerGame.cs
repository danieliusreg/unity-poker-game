using System;
using System.Collections.Generic;
using System.Linq;

public class PokerGame
{
    public Deck Deck { get; private set; }
    public Player Player1 { get; private set; }
    public Player Player2 { get; private set; }
    public List<Card> CommunityCards { get; private set; }

    public GameState State { get; private set; } 
    public int Pot { get; private set; } = 0;
    public int CurrentBet { get; private set; } = 0;
    public int BigBlind { get; private set; } = 20;
    public int SmallBlind { get; private set; } = 10;

    public Player Dealer { get; private set; }
    public Player SmallBlindPlayer { get; private set; }
    public Player BigBlindPlayer { get; private set; }

    public PokerGame()
    {
        Deck = new Deck();
        Player1 = new Player();
        Player2 = new Player();
        CommunityCards = new List<Card>();
        Pot = 0;
        CurrentBet = 0;
        State = GameState.PreFlop;

        Dealer = Player1;
        SmallBlindPlayer = Player1;
        BigBlindPlayer = Player2;
    }

    public void StartGame()
    {
        Deck = new Deck();
        Deck.Shuffle();

        CommunityCards.Clear();

        Player1.ResetForNewRound();
        Player2.ResetForNewRound();

        Pot = 0;
        CurrentBet = 0;
        State = GameState.PreFlop;

        if (Dealer == Player1)
        {
            SmallBlindPlayer = Player1;
            BigBlindPlayer = Player2;
        }
        else
        {
            SmallBlindPlayer = Player2;
            BigBlindPlayer = Player1;
        }

    }



    public void DealHoleCards()
    {
        for (int i = 0; i < 2; i++)
        {
            Player1.AddCard(Deck.DrawCard());
            Player2.AddCard(Deck.DrawCard());
        }

        State = GameState.PreFlop;
    }

    public void DealFlop()
    {
        for (int i = 0; i < 3; i++)
        {
            CommunityCards.Add(Deck.DrawCard());
        }

        State = GameState.Flop;
    }

    public void DealTurn()
    {
        CommunityCards.Add(Deck.DrawCard());
        State = GameState.Turn;
    }

    public void DealRiver()
    {
        CommunityCards.Add(Deck.DrawCard());
        State = GameState.River;
    }


    public void Bet(Player player, int amount)
    {
        if (amount > player.Chips)
            amount = player.Chips;

        player.Chips -= amount;
        player.CurrentBet += amount;

        if (player.CurrentBet > CurrentBet)
            CurrentBet = player.CurrentBet;

        Pot += amount;
    }

    public void Call(Player player)
    {
        int amountToCall = CurrentBet - player.CurrentBet;
        Bet(player, amountToCall);
    }

    public void Fold(Player player)
    {
        player.IsFolded = true;
    }

    public bool Check(Player player)
    {
        if (player.IsFolded)
            return false;

        return player.CurrentBet == CurrentBet;
    }

    public bool AreBetsEqual()
    {
        return Player1.CurrentBet == Player2.CurrentBet;
    }

    public Player? GetWinnerByFold()
    {
        if (Player1.IsFolded && !Player2.IsFolded)
            return Player2;

        if (Player2.IsFolded && !Player1.IsFolded)
            return Player1;

        return null; // dar niekas nelaimėjo per fold
    }

    public void AwardPot(Player winner)
    {
        if (winner != null)
        {
            winner.Chips += Pot;
        }

        Pot = 0;
    }


    public Player? GetWinnerByShowdown()    // ? metodas, kuris nustato laimėtoją pagal geriausią kombinaciją, naudojant BestHandFinder ir HandComparer klases, pvz.: Player? winner = game.GetWinnerByShowdown();
    {
        var finder = new BestHandFinder();
        var comparer = new HandComparer();

        var allCards1 = new List<Card>();
        allCards1.AddRange(Player1.Hand);
        allCards1.AddRange(CommunityCards);

        var allCards2 = new List<Card>();
        allCards2.AddRange(Player2.Hand);
        allCards2.AddRange(CommunityCards);

        var bestHand1 = finder.FindBestHand(allCards1);
        var bestHand2 = finder.FindBestHand(allCards2);

        int result = comparer.CompareHands(bestHand1, bestHand2);

        if (result == 1)
            return Player1;

        if (result == -1)
            return Player2;

        return null;
    }

    public bool TryGetWinner(out Player? winner)        // out parametras leidžia grąžinti laimėtoją, jei jis yra, ir nurodo, ar laimėtojas buvo rastas, pvz.: if (game.TryGetWinner(out Player? winner)) { ... }
    {
        // 1. tikrinam ar kas nors laimėjo per fold
        winner = GetWinnerByFold();

        if (winner != null)
            return true;

        // 2. jei ne – tikrinam showdown
        winner = GetWinnerByShowdown();

        if (winner != null)
            return true;

        // 3. jei nieko nėra
        return false;
    }    
    
    public void SplitPot()
    {
        int half = Pot / 2;
        Player1.Chips += half;
        Player2.Chips += half;
        Pot = 0;
    }

    public void ResetBets()
    {
        Player1.CurrentBet = 0;
        Player2.CurrentBet = 0;
        CurrentBet = 0;
    }


    public void PostBlinds()
    {
        Bet(SmallBlindPlayer, SmallBlind);
        Bet(BigBlindPlayer, BigBlind);
    }

    public void SwitchDealer()
    {
        if (Dealer == Player1)
            Dealer = Player2;
        else
            Dealer = Player1;
    }
}