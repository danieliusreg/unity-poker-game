using System;
using System.Collections.Generic;
using System.Linq;

public class HandComparer
{
    private HandEvaluator evaluator = new HandEvaluator();

    public int CompareHands(List<Card> hand1, List<Card> hand2)
    {
        var rank1 = evaluator.Evaluate(hand1);
        var rank2 = evaluator.Evaluate(hand2);

        if (rank1 > rank2)
            return 1;

        if (rank1 < rank2)
            return -1;

        //switch case, kuris lygina rankus pagal jų ranką (pvz., jei abu žaidėjai turi vienodą ranką, lygina juos pagal aukščiausią kortą ir t.t.)
        switch (rank1)
        {
            case HandRank.RoyalFlush:
                return CompareRoyalFlush(hand1, hand2);

            case HandRank.StraightFlush:
                return CompareStraightFlush(hand1, hand2);

            case HandRank.FourOfAKind:
                return CompareFourOfAKind(hand1, hand2);

            case HandRank.FullHouse:
                return CompareFullHouse(hand1, hand2);

            case HandRank.Flush:
                return CompareFlush(hand1, hand2);

            case HandRank.Straight:
                return CompareStraight(hand1, hand2);

            case HandRank.ThreeOfAKind:
                return CompareThreeOfAKind(hand1, hand2);

            case HandRank.TwoPair:
                return CompareTwoPair(hand1, hand2);

            case HandRank.OnePair:
                return CompareOnePair(hand1, hand2);

            case HandRank.HighCard:
                return CompareHighCard(hand1, hand2);

            default:
                return 0;
        }
    }

    private int CompareHighCard(List<Card> hand1, List<Card> hand2)
    {
        var numbers1 = hand1
            .Select(c => (int)c.Rank)
            .OrderByDescending(n => n)
            .ToList();

        var numbers2 = hand2
            .Select(c => (int)c.Rank)
            .OrderByDescending(n => n)
            .ToList();

        for (int i = 0; i < 5; i++)
        {
            if (numbers1[i] > numbers2[i])
                return 1;

            if (numbers1[i] < numbers2[i])
                return -1;
        }

        return 0; // lygiosios
    }
    private int CompareOnePair(List<Card> hand1, List<Card> hand2)
    {
        // randam poras
        var pair1 = hand1
            .GroupBy(c => c.Rank)
            .First(g => g.Count() == 2)
            .Key;

        var pair2 = hand2
            .GroupBy(c => c.Rank)
            .First(g => g.Count() == 2)
            .Key;

        // lyginam poras
        if (pair1 > pair2)
            return 1;

        if (pair1 < pair2)
            return -1;

        // jei poros vienodos → imam kickerius (likusias 3 kortas)
        var kickers1 = hand1
            .Where(c => c.Rank != pair1)
            .Select(c => (int)c.Rank)
            .OrderByDescending(n => n)
            .ToList();

        var kickers2 = hand2
            .Where(c => c.Rank != pair2)
            .Select(c => (int)c.Rank)
            .OrderByDescending(n => n)
            .ToList();

        // lyginam kickerius
        for (int i = 0; i < 3; i++)
        {
            if (kickers1[i] > kickers2[i])
                return 1;

            if (kickers1[i] < kickers2[i])
                return -1;
        }

        return 0; // visiškai lygios
    }

    private int CompareTwoPair(List<Card> hand1, List<Card> hand2)
    {
        // randam poras
        var pairs = hand1
            .GroupBy(c => c.Rank)
            .Where(g => g.Count() == 2)
            .OrderByDescending(g => g.Key)
            .ToList();

        var pairs2 = hand2
            .GroupBy(c => c.Rank)
            .Where(g => g.Count() == 2)
            .OrderByDescending(g => g.Key)
            .ToList();

        var highPair = pairs[0].Key;
        var lowPair = pairs[1].Key;
        var highPair2 = pairs2[0].Key;
        var lowPair2 = pairs2[1].Key;

        // lyginam poras
        if (highPair > highPair2)
            return 1;

        if (highPair < highPair2)
            return -1;

        if (lowPair > lowPair2)
            return 1;

        if (lowPair < lowPair2)
            return -1;

        // jei poros vienodos → imam kickerius (likusias 3 kortas)
        var kickers1 = hand1
            .Where(c => c.Rank != highPair && c.Rank != lowPair)
            .Select(c => (int)c.Rank)
            .OrderByDescending(n => n)
            .ToList();

        var kickers2 = hand2
            .Where(c => c.Rank != highPair2 && c.Rank != lowPair2)
            .Select(c => (int)c.Rank)
            .OrderByDescending(n => n)
            .ToList();

        // lyginam kickerius
        for (int i = 0; i < 1; i++)
        {
            if (kickers1[i] > kickers2[i])
                return 1;

            if (kickers1[i] < kickers2[i])
                return -1;
        }

        return 0; // visiškai lygios
    }

    private int CompareThreeOfAKind(List<Card> hand1, List<Card> hand2)
    {
        // randam poras
        var pair1 = hand1
            .GroupBy(c => c.Rank)
            .First(g => g.Count() == 3)
            .Key;

        var pair2 = hand2
            .GroupBy(c => c.Rank)
            .First(g => g.Count() == 3)
            .Key;

        // lyginam poras
        if (pair1 > pair2)
            return 1;

        if (pair1 < pair2)
            return -1;

        // jei poros vienodos → imam kickerius (likusias 3 kortas)
        var kickers1 = hand1
            .Where(c => c.Rank != pair1)
            .Select(c => (int)c.Rank)
            .OrderByDescending(n => n)
            .ToList();

        var kickers2 = hand2
            .Where(c => c.Rank != pair2)
            .Select(c => (int)c.Rank)
            .OrderByDescending(n => n)
            .ToList();

        // lyginam kickerius
        for (int i = 0; i < 2; i++)
        {
            if (kickers1[i] > kickers2[i])
                return 1;

            if (kickers1[i] < kickers2[i])
                return -1;
        }

        return 0; // visiškai lygios
    }

    private int CompareStraight(List<Card> hand1, List<Card> hand2)
    {

        var straight1 = hand1
            .Select(c => (int)c.Rank)
            .OrderBy(number => number)
            .ToList();

        var straight2 = hand2
            .Select(c => (int)c.Rank)
            .OrderBy(number => number)
            .ToList();

            int high1 = (straight1[0] == 2 && straight1[4] == 14) ? 5 : straight1[4];
            int high2 = (straight2[0] == 2 && straight2[4] == 14) ? 5 : straight2[4];

            if (high1 > high2)
                return 1;

            if (high1 < high2)
                return -1;
        

        return 0; // visiškai lygios
    }

    private int CompareFlush(List<Card> hand1, List<Card> hand2)
    {

        var numbers1 = hand1
            .Select(c => (int)c.Rank)
            .OrderByDescending(n => n)
            .ToList();

        var numbers2 = hand2
            .Select(c => (int)c.Rank)
            .OrderByDescending(n => n)
            .ToList();

        for (int i = 0; i < 5; i++)
        {
            if (numbers1[i] > numbers2[i])
                return 1;

            if (numbers1[i] < numbers2[i])
                return -1;
        }

        return 0; // lygiosios
        
    }

     private int CompareFullHouse(List<Card> hand1, List<Card> hand2)
    {
        var groups1 = hand1
            .GroupBy(c => c.Rank)
            .ToList();

        var three1 = groups1.First(g => g.Count() == 3);
        var pair1 = groups1.First(g => g.Count() == 2);

        var groups2 = hand2
            .GroupBy(c => c.Rank)
            .ToList();

        var three2 = groups2.First(g => g.Count() == 3);
        var pair2 = groups2.First(g => g.Count() == 2);

        var threeRank1 = three1.Key;
        var pairRank1 = pair1.Key;

        var threeRank2 = three2.Key;
        var pairRank2 = pair2.Key;
        
        // lyginam poras
        if (threeRank1 > threeRank2)
            return 1;

        if (threeRank1 < threeRank2)
            return -1;

        if (pairRank1 > pairRank2)
            return 1;

        if (pairRank1 < pairRank2)
            return -1;

        return 0; // visiškai lygios
    }

    private int CompareFourOfAKind(List<Card> hand1, List<Card> hand2)
    {
        // randam poras
        var pair1 = hand1
            .GroupBy(c => c.Rank)
            .First(g => g.Count() == 4)
            .Key;

        var pair2 = hand2
            .GroupBy(c => c.Rank)
            .First(g => g.Count() == 4)
            .Key;

        // lyginam poras
        if (pair1 > pair2)
            return 1;

        if (pair1 < pair2)
            return -1;

        // jei poros vienodos → imam kickerius (likusias 3 kortas)
        var kickers1 = hand1
            .Where(c => c.Rank != pair1)
            .Select(c => (int)c.Rank)
            .OrderByDescending(n => n)
            .ToList();

        var kickers2 = hand2
            .Where(c => c.Rank != pair2)
            .Select(c => (int)c.Rank)
            .OrderByDescending(n => n)
            .ToList();

        // lyginam kickerius
        for (int i = 0; i < 1; i++)
        {
            if (kickers1[i] > kickers2[i])
                return 1;

            if (kickers1[i] < kickers2[i])
                return -1;
        }

        return 0; // visiškai lygios
    }

    private int CompareStraightFlush(List<Card> hand1, List<Card> hand2)
    {

        var straight1 = hand1
            .Select(c => (int)c.Rank)
            .OrderBy(number => number)
            .ToList();

        var straight2 = hand2
            .Select(c => (int)c.Rank)
            .OrderBy(number => number)
            .ToList();

            int high1 = (straight1[0] == 2 && straight1[4] == 14) ? 5 : straight1[4];
            int high2 = (straight2[0] == 2 && straight2[4] == 14) ? 5 : straight2[4];

            if (high1 > high2)
                return 1;

            if (high1 < high2)
                return -1;
        

        return 0; // visiškai lygios
    }

    private int CompareRoyalFlush(List<Card> hand1, List<Card> hand2)
    {
        return 0; // visiškai lygios
    }
    
}