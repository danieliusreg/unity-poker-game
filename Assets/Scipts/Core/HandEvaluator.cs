using System;
using System.Collections.Generic;
using System.Linq;

public class HandEvaluator : IHandEvaluator
{

    private bool IsStraight(List<Card> hand)
    {
        var groups_rank_numbers = hand
                .Select(card => (int)card.Rank)
                .OrderBy(number => number)
                .ToList();

        if (groups_rank_numbers.Distinct().Count() != 5)
            {
                return false;
            }
            else if (
                groups_rank_numbers[0] == 2 &&
                groups_rank_numbers[1] == 3 &&
                groups_rank_numbers[2] == 4 &&
                groups_rank_numbers[3] == 5 &&
                groups_rank_numbers[4] == 14)
            {
                return true;
            }
            else
            {
                for (int i = 0; i < 4; i++)
                {
                    //Console.WriteLine($"groups_rank_numbers[{i}]: {groups_rank_numbers[i]}, groups_rank_numbers[{i + 1}]: {groups_rank_numbers[i + 1]}");
                    if (groups_rank_numbers[i] + 1 != groups_rank_numbers[i + 1])
                    {   
                        return false;
                    }
                }
            }

            return true;
    }


    public HandRank Evaluate(List<Card> hand)
    {
        //lambda funkcija, kuri grupuoja kortas pagal rank ir grąžina kiekvienos grupės skaičių, o tada surikiuoja juos mažėjimo tvarka
        var groups_rank = hand
            .GroupBy(card => card.Rank)
            .Select(groups_rank => groups_rank.Count())
            .OrderByDescending(count => count)
            .ToList();

        var groups_suit = hand
            .GroupBy(card => card.Suit)
            .Select(groups_suit => groups_suit.Count())
            .OrderByDescending(count => count)
            .ToList();

        var numbers = hand
            .Select(card => (int)card.Rank)
            .OrderBy(n => n)
            .ToList();

        bool isStraight = IsStraight(hand);
        bool isFlush = groups_suit[0] == 5;

        if (isStraight && isFlush && numbers[0] == 10)
            return HandRank.RoyalFlush;

        if (isStraight && isFlush)
                    return HandRank.StraightFlush;

        if (groups_rank[0] == 4)
            return HandRank.FourOfAKind;

        if (groups_rank[0] == 3 && groups_rank[1] == 2)
            return HandRank.FullHouse;

        if (isFlush)
            return HandRank.Flush;

        if (isStraight)
            return HandRank.Straight;

        if (groups_rank[0] == 3)
            return HandRank.ThreeOfAKind;

        if (groups_rank[0] == 2 && groups_rank[1] == 2)
            return HandRank.TwoPair;

        if (groups_rank[0] == 2)
            return HandRank.OnePair;

        return HandRank.HighCard;
    }
}