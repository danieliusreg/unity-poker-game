using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class PokerGameManager : MonoBehaviour
{
    public TextMeshProUGUI potText;
    public TextMeshProUGUI resultText;
    public TextMeshProUGUI player1ChipsText;
    public TextMeshProUGUI player2ChipsText;

    // === NAUJI UI ELEMENTAI ===
    public TextMeshProUGUI historyText;       // Log'as ekrane - priskirk Unity Inspector'e
    public TextMeshProUGUI handStrengthText;  // Rankos stiprumas - priskirk Unity Inspector'e

    private List<Card> highlightedCards = new List<Card>();
    
    public GameObject cardPrefab;
    public Transform player1CardsArea;
    public Transform player2CardsArea;
    public Transform boardCardsArea;

    public TMP_InputField betAmountInput;

    public Button foldButton;
    public Button checkButton;
    public Button betButton;
    public Button callButton;
    public Button exitbutton;

    public Button newRoundButton;

    private PokerGame game;
    private bool roundStarted = false;
    private bool revealPlayer2Cards = false;
    private bool isGameOver = false;

    // === NAUJI KINTAMIEJI ===
    private RoundHistory roundHistory = new RoundHistory();

    private void Start()
    {
        game = new PokerGame();
        StartNewRound();
    }


    public void StartNewRound()
    {
        if (isGameOver) return;

        game.StartGame();
        game.DealHoleCards();

        roundStarted = true;
        revealPlayer2Cards = false;
        highlightedCards.Clear();

        // === NAUJAS KODAS: išvalome istoriją naujo raundo pradžioje ===
        roundHistory.Clear();
        roundHistory.AddEvent("Naujas raundas pradėtas", GameState.PreFlop);
        UpdateHistoryUI();

        // === NAUJAS KODAS: paslepiame rankos stiprumą ===
        if (handStrengthText != null)
            handStrengthText.text = "";

        resultText.text = "Naujas raundas pradėtas";
        UpdateUI();
        UpdateButtons();
    }

    public void NewGame()
    {
        game = new PokerGame();
        roundStarted = false;
        revealPlayer2Cards = false;
        highlightedCards.Clear();
        isGameOver = false;

        // === NAUJAS KODAS ===
        roundHistory.Clear();
        UpdateHistoryUI();

        StartNewRound();
    }

    private void AdvanceToNextStage()
    {
        if (!roundStarted) return;

        if (game.Player1.IsFolded || game.Player2.IsFolded)
        {
            EndRoundByFold();
            return;
        }

        if (!game.AreBetsEqual())
            return;

        game.ResetBets();

        if (game.CommunityCards.Count == 0)
        {
            game.DealFlop();
            resultText.text = "Išdalintas Flop";
            // === NAUJAS KODAS ===
            roundHistory.AddEvent("Išdalintas Flop", GameState.Flop);
        }
        else if (game.CommunityCards.Count == 3)
        {
            game.DealTurn();
            resultText.text = "Išdalintas Turn";
            // === NAUJAS KODAS ===
            roundHistory.AddEvent("Išdalintas Turn", GameState.Turn);
        }
        else if (game.CommunityCards.Count == 4)
        {
            game.DealRiver();
            resultText.text = "Išdalintas River";
            // === NAUJAS KODAS ===
            roundHistory.AddEvent("Išdalintas River", GameState.River);
        }
        else if (game.CommunityCards.Count == 5)
        {
            Showdown();
            return;
        }

        // === NAUJAS KODAS ===
        UpdateHistoryUI();

        UpdateUI();
        UpdateButtons();

        if (roundStarted && IsAllInSituation())
        {
            AdvanceToNextStage();
        }
    }

    private void EndRoundByFold()
    {
        Player winner = game.GetWinnerByFold();

        if (winner != null)
        {
            game.AwardPot(winner);

            if (CheckGameOver())
            {
                UpdateUI();
                return;
            }

            revealPlayer2Cards = true;

            if (winner == game.Player1)
            {
                resultText.text = "Tu laimėjai per fold!";
                // === NAUJAS KODAS ===
                roundHistory.AddEvent("Tu laimėjai per fold!", GameState.Showdown);
            }
            else
            {
                resultText.text = "Player 2 laimėjo per fold!";
                // === NAUJAS KODAS ===
                roundHistory.AddEvent("Player 2 laimėjo per fold!", GameState.Showdown);
            }
        }

        // === NAUJAS KODAS ===
        UpdateHistoryUI();

        roundStarted = false;
        UpdateUI();
        UpdateButtons();
    }


    public void Player1Bet()
    {
        if (game.Player1.Chips <= 0)
        {
            resultText.text = "Nebeturi žetonų.";
            return;
        }

        if (!roundStarted) return;

        if (string.IsNullOrWhiteSpace(betAmountInput.text))
        {
            resultText.text = "Įvesk statymo sumą";
            return;
        }

        if (!int.TryParse(betAmountInput.text, out int amount))
        {
            resultText.text = "Neteisinga suma";
            return;
        }

        if (amount <= 0)
        {
            resultText.text = "Statymas turi būti didesnis už 0";
            return;
        }

        if (amount > game.Player1.Chips)
        {
            resultText.text = "Neturi tiek chipų";
            return;
        }

        // === NAUJAS KODAS: try/catch su savo išimtimi ===
        try
        {
            game.Bet(game.Player1, amount);
        }
        catch (InvalidBetException ex)
        {
            resultText.text = ex.Message;
            return;
        }
        catch (PokerException ex)
        {
            resultText.text = ex.Message;
            return;
        }

        resultText.text = "Tu pastatei " + amount;
        betAmountInput.text = "";

        // === NAUJAS KODAS ===
        roundHistory.AddEvent("Tu pastatei " + amount, game.State);
        UpdateHistoryUI();

        DoSimpleAIAction();

        if (roundStarted)
            AdvanceToNextStage();

        UpdateUI();
        UpdateButtons();
    }

    public void Showdown()
    {
        if (!roundStarted) return;

        revealPlayer2Cards = true;

        var finder = new BestHandFinder();
        var evaluator = new HandEvaluator();

        var allCards1 = new List<Card>();
        allCards1.AddRange(game.Player1.Hand);
        allCards1.AddRange(game.CommunityCards);

        var allCards2 = new List<Card>();
        allCards2.AddRange(game.Player2.Hand);
        allCards2.AddRange(game.CommunityCards);

        var bestHand1 = finder.FindBestHand(allCards1);
        var bestHand2 = finder.FindBestHand(allCards2);

        var rank1 = evaluator.Evaluate(bestHand1);
        var rank2 = evaluator.Evaluate(bestHand2);

        if (game.TryGetWinner(out Player winner) && winner != null)
        {
            if (winner == game.Player1)
            {
                highlightedCards = bestHand1;

                // === NAUJAS KODAS: GameResult + lietuviški tekstai ===
                var result = GameResult<Player>.Win(winner, game.Pot, rank1);
                resultText.text = "Tu laimėjai! " + rank1.ToLithuanian();

                if (handStrengthText != null)
                    handStrengthText.text = rank1.ToStrengthText();

                roundHistory.AddEvent("Tu laimėjai su: " + rank1.ToLithuanian(), GameState.Showdown);
            }
            else
            {
                highlightedCards = bestHand2;

                // === NAUJAS KODAS ===
                var result = GameResult<Player>.Win(winner, game.Pot, rank2);
                resultText.text = "Player 2 laimėjo! " + rank2.ToLithuanian();

                if (handStrengthText != null)
                    handStrengthText.text = rank2.ToStrengthText();

                roundHistory.AddEvent("Player 2 laimėjo su: " + rank2.ToLithuanian(), GameState.Showdown);
            }

            game.AwardPot(winner);
        }
        else
        {
            highlightedCards.Clear();
            resultText.text = "Lygiosios!";
            game.SplitPot();

            // === NAUJAS KODAS ===
            roundHistory.AddEvent("Lygiosios! Puodas padalintas.", GameState.Showdown);
        }

        // === NAUJAS KODAS ===
        UpdateHistoryUI();

        roundStarted = false;

        if (CheckGameOver())
        {
            UpdateUI();
            UpdateButtons();
            return;
        }

        UpdateUI();
        UpdateButtons();
    }

    private void UpdateUI()
    {
        potText.text = "" + game.Pot;

        DrawCards(game.Player1.Hand, player1CardsArea, true);
        DrawCards(game.CommunityCards, boardCardsArea, true);

        player1ChipsText.text = "" + game.Player1.Chips;
        player2ChipsText.text = "" + game.Player2.Chips;

        if (revealPlayer2Cards)
            DrawCards(game.Player2.Hand, player2CardsArea, true);
        else
            DrawCards(game.Player2.Hand, player2CardsArea, false);
    }

    // === NAUJAS METODAS: atnaujina istorijos tekstą ekrane ===
    private void UpdateHistoryUI()
    {
        if (historyText == null) return;

        var sb = new System.Text.StringBuilder();
        foreach (var e in roundHistory.GetLastEvents(6))
        {
            sb.AppendLine(e.Message);
        }
        historyText.text = sb.ToString();
    }

    private void UpdateButtons()
    {
        if (isGameOver)
        {
            newRoundButton.interactable = false;
            betButton.interactable = false;
            checkButton.interactable = false;
            foldButton.interactable = false;
            callButton.interactable = false;
            return;
        }

        if (!roundStarted)
        {
            newRoundButton.interactable = true;
            betButton.interactable = false;
            checkButton.interactable = false;
            foldButton.interactable = false;
            callButton.interactable = false;
            return;
        }

        if (IsAllInSituation())
        {
            newRoundButton.interactable = false;
            betButton.interactable = false;
            checkButton.interactable = false;
            foldButton.interactable = false;
            callButton.interactable = false;
            return;
        }

        bool playerCanAct = game.Player1.Chips > 0;

        newRoundButton.interactable = false;
        betButton.interactable = playerCanAct;
        foldButton.interactable = playerCanAct;
        callButton.interactable = playerCanAct && game.CurrentBet > 0;
        checkButton.interactable = playerCanAct && game.CurrentBet == 0;
    }

    public void Player1Call()
    {
        if (game.Player1.Chips <= 0)
        {
            resultText.text = "Nebeturi žetonų.";
            return;
        }

        if (!roundStarted) return;

        if (game.CurrentBet == 0)
        {
            resultText.text = "Nėra ką callinti, gali checkinti";
            return;
        }

        // === NAUJAS KODAS: try/catch ===
        try
        {
            game.Call(game.Player1);
        }
        catch (PokerException ex)
        {
            resultText.text = ex.Message;
            return;
        }

        resultText.text = "Tu: Call";

        // === NAUJAS KODAS ===
        roundHistory.AddEvent("Tu: Call", game.State);
        UpdateHistoryUI();

        DoSimpleAIAction();

        if (roundStarted)
            AdvanceToNextStage();

        UpdateUI();
        UpdateButtons();
    }

    public void Player1Fold()
    {
        if (!roundStarted) return;

        game.Fold(game.Player1);

        // === NAUJAS KODAS ===
        roundHistory.AddEvent("Tu: Fold", game.State);
        UpdateHistoryUI();

        EndRoundByFold();
    }

    public void Player1Check()
    {
        if (game.Player1.Chips <= 0)
        {
            resultText.text = "Nebeturi žetonų.";
            return;
        }

        if (!roundStarted) return;

        bool success = game.Check(game.Player1);

        if (!success)
        {
            resultText.text = "Negalima checkinti";
            return;
        }

        resultText.text = "Tu: Check";

        // === NAUJAS KODAS ===
        roundHistory.AddEvent("Tu: Check", game.State);
        UpdateHistoryUI();

        DoSimpleAIAction();

        if (roundStarted)
            AdvanceToNextStage();

        UpdateUI();
        UpdateButtons();
    }

    private void ClearCardArea(Transform area)
    {
        for (int i = area.childCount - 1; i >= 0; i--)
        {
            Destroy(area.GetChild(i).gameObject);
        }
    }

    private void DrawCards(List<Card> cards, Transform area, bool faceUp)
    {
        ClearCardArea(area);

        foreach (var card in cards)
        {
            GameObject obj = Instantiate(cardPrefab, area);
            CardView view = obj.GetComponent<CardView>();

            view.Setup(card, faceUp);

            if (highlightedCards.Count == 0)
            {
                view.SetNormal();
            }
            else
            {
                bool isHighlighted = highlightedCards.Contains(card);
                view.SetHighlight(isHighlighted);
            }
        }
    }

    private bool IsAllInSituation()
    {
        return game.Player1.Chips == 0 || game.Player2.Chips == 0;
    }

    private void DoSimpleAIAction()
    {
        if (!roundStarted) return;

        int strength = GetAIHandStrength();
        int currentBet = game.CurrentBet;
        int aiChips = game.Player2.Chips;

        float betRatio = aiChips > 0 ? (float)currentBet / aiChips : 1f;

        if (currentBet == 0)
        {
            if (strength == 2)
            {
                int betAmount = Mathf.Min(50, aiChips);
                game.Bet(game.Player2, betAmount);
                resultText.text = $"Player 2: Bet {betAmount}";
                // === NAUJAS KODAS ===
                roundHistory.AddEvent($"AI: Bet {betAmount}", game.State);
            }
            else if (strength == 1)
            {
                if (Random.value < 0.3f)
                {
                    int betAmount = Mathf.Min(20, aiChips);
                    game.Bet(game.Player2, betAmount);
                    resultText.text = $"Player 2: Bet {betAmount}";
                    // === NAUJAS KODAS ===
                    roundHistory.AddEvent($"AI: Bet {betAmount}", game.State);
                }
                else
                {
                    game.Check(game.Player2);
                    resultText.text = "Player 2: Check";
                    // === NAUJAS KODAS ===
                    roundHistory.AddEvent("AI: Check", game.State);
                }
            }
            else
            {
                game.Check(game.Player2);
                resultText.text = "Player 2: Check";
                // === NAUJAS KODAS ===
                roundHistory.AddEvent("AI: Check", game.State);
            }
        }
        else
        {
            if (strength == 2)
            {
                if (Random.value < 0.4f && aiChips > currentBet + 20)
                {
                    int raiseAmount = Mathf.Min(currentBet + 40, aiChips);
                    game.Bet(game.Player2, raiseAmount);
                    resultText.text = $"Player 2: Raise {raiseAmount}";
                    // === NAUJAS KODAS ===
                    roundHistory.AddEvent($"AI: Raise {raiseAmount}", game.State);
                }
                else
                {
                    game.Call(game.Player2);
                    resultText.text = "Player 2: Call";
                    // === NAUJAS KODAS ===
                    roundHistory.AddEvent("AI: Call", game.State);
                }
            }
            else if (strength == 1)
            {
                if (betRatio <= 0.2f)
                {
                    game.Call(game.Player2);
                    resultText.text = "Player 2: Call";
                    // === NAUJAS KODAS ===
                    roundHistory.AddEvent("AI: Call", game.State);
                }
                else
                {
                    game.Fold(game.Player2);
                    // === NAUJAS KODAS ===
                    roundHistory.AddEvent("AI: Fold", game.State);
                    EndRoundByFold();
                    return;
                }
            }
            else
            {
                if (betRatio <= 0.08f)
                {
                    game.Call(game.Player2);
                    resultText.text = "Player 2: Call";
                    // === NAUJAS KODAS ===
                    roundHistory.AddEvent("AI: Call", game.State);
                }
                else
                {
                    game.Fold(game.Player2);
                    // === NAUJAS KODAS ===
                    roundHistory.AddEvent("AI: Fold", game.State);
                    EndRoundByFold();
                    return;
                }
            }
        }

        // === NAUJAS KODAS ===
        UpdateHistoryUI();
    }   

    private int GetAIHandStrength()
    {
        var finder = new BestHandFinder();
        var evaluator = new HandEvaluator();

        var allCards = new List<Card>();
        allCards.AddRange(game.Player2.Hand);
        allCards.AddRange(game.CommunityCards);

        if (allCards.Count < 5)
        {
            return EvaluatePreFlop();
        }

        var bestHand = finder.FindBestHand(allCards);
        var rank = evaluator.Evaluate(bestHand);

        switch (rank)
        {
            case HandRank.Flush:
            case HandRank.FullHouse:
            case HandRank.FourOfAKind:
            case HandRank.StraightFlush:
            case HandRank.RoyalFlush:
                return 2;

            case HandRank.Straight:
            case HandRank.ThreeOfAKind:
            case HandRank.TwoPair:
                return 1;

            default:
                return 0;
        }
    }

    private int EvaluatePreFlop()
    {
        var c1 = game.Player2.Hand[0];
        var c2 = game.Player2.Hand[1];

        bool pair = c1.Rank == c2.Rank;
        bool suited = c1.Suit == c2.Suit;

        int high = Mathf.Max((int)c1.Rank, (int)c2.Rank);
        int low = Mathf.Min((int)c1.Rank, (int)c2.Rank);

        if (pair && high >= (int)Rank.Ten) return 2;
        if (pair) return 1;

        if (high >= (int)Rank.Ace && low >= (int)Rank.Ten) return 2;

        if (suited && high >= (int)Rank.Jack) return 1;

        return 0;
    }

    public void ExitGame()
    {
        Application.Quit();
    }

    private bool CheckGameOver()
    {
        if (game.Player1.Chips <= 0)
        {
            resultText.text = "Pralaimėjai visus žetonus. Game Over.";
            roundStarted = false;
            isGameOver = true;
            UpdateButtons();
            return true;
        }

        if (game.Player2.Chips <= 0)
        {
            resultText.text = "Laimėjai! Player 2 nebeturi žetonų.";
            roundStarted = false;
            isGameOver = true;
            UpdateButtons();
            return true;
        }

        return false;
    }
}