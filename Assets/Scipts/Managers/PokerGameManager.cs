using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class PokerGameManager : MonoBehaviour
{
    public TextMeshProUGUI player1CardsText;
    public TextMeshProUGUI player2CardsText;
    public TextMeshProUGUI communityCardsText;
    public TextMeshProUGUI potText;
    public TextMeshProUGUI resultText;

    public Button newRoundButton;
    public Button flopButton;
    public Button turnButton;
    public Button riverButton;
    public Button bet100Button;
    public Button callButton;
    public Button showdownButton;

    private PokerGame game;
    private bool roundStarted = false;
    private bool revealPlayer2Cards = false;

    private void Start()
    {
        StartNewRound();
        revealPlayer2Cards = false;
    }

    

    public void StartNewRound()
    {
        game = new PokerGame();
        game.StartGame();
        game.DealHoleCards();

        roundStarted = true;

        resultText.text = "Naujas raundas pradėtas";
        UpdateUI();
        UpdateButtons();
    }

    public void DealFlop()
    {
        Debug.Log("Flop button pressed");

        if (!roundStarted) return;

        game.DealFlop();
        resultText.text = "Išdalintas Flop";
        UpdateUI();
        UpdateButtons();
    }

    public void DealTurn()
    {
        if (!roundStarted) return;

        game.DealTurn();
        resultText.text = "Išdalintas Turn";
        UpdateUI();
        UpdateButtons();
    }

    public void DealRiver()
    {
        if (!roundStarted) return;

        game.DealRiver();
        resultText.text = "Išdalintas River";
        UpdateUI();
        UpdateButtons();
    }

    public void Player1Bet100()
    {
        if (!roundStarted) return;

        game.Bet(game.Player1, 100);
        resultText.text = "Player 1 pastatė 100";
        UpdateUI();
        UpdateButtons();
    }

    public void Player2Call()
    {
        if (!roundStarted) return;

        game.Call(game.Player2);
        resultText.text = "Player 2 call";
        UpdateUI();
        UpdateButtons();
    }

    public void Showdown()
    {
        revealPlayer2Cards = true;

        Debug.Log("1 Player1 hand count: " + game.Player1.Hand.Count);
        Debug.Log("1 Player2 hand count: " + game.Player2.Hand.Count);

        if (!roundStarted) return;

        Debug.Log("2 Player1 hand count: " + game.Player1.Hand.Count);
        Debug.Log("2 Player2 hand count: " + game.Player2.Hand.Count);

        if (game.TryGetWinner(out Player winner) && winner != null)
        {
            if (winner == game.Player1)
                resultText.text = "Player 1 laimėjo!";
            else if (winner == game.Player2)
                resultText.text = "Player 2 laimėjo!";

            Debug.Log("3 Player1 hand count: " + game.Player1.Hand.Count);
            Debug.Log("3 Player2 hand count: " + game.Player2.Hand.Count);

            game.AwardPot(winner);

            Debug.Log("4 Player1 hand count: " + game.Player1.Hand.Count);
            Debug.Log("4 Player2 hand count: " + game.Player2.Hand.Count);
        }
        else
        {
            resultText.text = "Lygiosios!";
            game.SplitPot();
        }

        Debug.Log("5 Player1 hand count: " + game.Player1.Hand.Count);
        Debug.Log("5 Player2 hand count: " + game.Player2.Hand.Count);

        roundStarted = false;

        UpdateUI();
        UpdateButtons();

        Debug.Log("po update ui Player1 hand count: " + game.Player1.Hand.Count);
        Debug.Log("po update ui Player2 hand count: " + game.Player2.Hand.Count);
    }

    private void UpdateUI()
    {
        player1CardsText.text = "Player 1:\n" + CardsToString(game.Player1.Hand);
        //player2CardsText.text = "Player 2:\n" + CardsToString(game.Player2.Hand);
        player2CardsText.text = "Player 2:\n[Hidden] [Hidden]";
        communityCardsText.text = "Board: " + CardsToString(game.CommunityCards);
        potText.text = "Pot: " + game.Pot;

        if (revealPlayer2Cards)
            player2CardsText.text = "Player 2:\n" + CardsToString(game.Player2.Hand);
        else
            player2CardsText.text = "Player 2:\n[Hidden] [Hidden]";
    }

    private string CardsToString(List<Card> cards)
    {
        if (cards == null || cards.Count == 0)
            return "-";

        string result = "";
        foreach (var card in cards)
        {
            result += card.ToString("short", null) + " ";
        }

        return result;
    }

    private void UpdateButtons()
    {
        if (!roundStarted)
        {
            newRoundButton.interactable = true;
            flopButton.interactable = false;
            turnButton.interactable = false;
            riverButton.interactable = false;
            bet100Button.interactable = false;
            callButton.interactable = false;
            showdownButton.interactable = false;
            return;
        }

        newRoundButton.interactable = true;

        int boardCount = game.CommunityCards.Count;

        flopButton.interactable = boardCount == 0;
        turnButton.interactable = boardCount == 3;
        riverButton.interactable = boardCount == 4;
        showdownButton.interactable = boardCount == 5;

        bet100Button.interactable = boardCount < 5;
        callButton.interactable = boardCount < 5;
    }

    
}