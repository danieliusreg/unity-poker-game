using System;
using System.Collections.Generic;
using System.Linq;

public class BestHandFinder
{
    private HandComparer comparer = new HandComparer();

    public List<Card> FindBestHand(List<Card> cards)
    {
        var allHands = GenerateFiveCardCombinations(cards);

        List<Card> bestHand = allHands[0];

        for (int i = 1; i < allHands.Count; i++)
        {
            if (comparer.CompareHands(allHands[i], bestHand) > 0)
            {
                bestHand = allHands[i];
            }
        }

        return bestHand;
    }

    private List<List<Card>> GenerateFiveCardCombinations(List<Card> cards)
    {
        var result = new List<List<Card>>();

        for (int a = 0; a < cards.Count - 4; a++)
        {
            for (int b = a + 1; b < cards.Count - 3; b++)
            {
                for (int c = b + 1; c < cards.Count - 2; c++)
                {
                    for (int d = c + 1; d < cards.Count - 1; d++)
                    {
                        for (int e = d + 1; e < cards.Count; e++)
                        {
                            result.Add(new List<Card>
                            {
                                cards[a],
                                cards[b],
                                cards[c],
                                cards[d],
                                cards[e]
                            });
                        }
                    }
                }
            }
        }

        return result;
    }
}