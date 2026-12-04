using System.Collections.Generic;
using System.Linq;


public static class CardExtensions
{
    public static string ToLithuanian(this HandRank rank)
    {
        return rank switch
        {
            HandRank.HighCard      => "Aukšta korta",
            HandRank.OnePair       => "Pora",
            HandRank.TwoPair       => "Dvi poros",
            HandRank.ThreeOfAKind  => "Trijulė",
            HandRank.Straight      => "Gatvė",
            HandRank.Flush         => "Spalva",
            HandRank.FullHouse     => "Pilnas namas",
            HandRank.FourOfAKind   => "Keturiukė",
            HandRank.StraightFlush => "Spalvota gatvė",
            HandRank.RoyalFlush    => "Karališka spalvota gatvė",
            _                      => "Nežinoma"
        };
    }

    public static string ToStrengthText(this HandRank rank)
    {
        return rank switch
        {
            HandRank.HighCard     => "Silpna ranka",
            HandRank.OnePair      => "Vidutinė ranka",
            HandRank.TwoPair      => "Gera ranka",
            HandRank.ThreeOfAKind => "Stipri ranka",
            HandRank.Straight     => "Stipri ranka",
            HandRank.Flush        => "Labai stipri ranka",
            HandRank.FullHouse    => "Labai stipri ranka",
            HandRank.FourOfAKind  => "Puiki ranka!",
            _                     => "Nepakartojama ranka!"
        };
    }

    public static string ToSymbol(this Card card)
    {
        string suitSymbol = card.Suit switch
        {
            Suit.Spades   => "♠",
            Suit.Hearts   => "♥",
            Suit.Diamonds => "♦",
            Suit.Clubs    => "♣",
            _             => "?"
        };

        string rankStr = card.Rank switch
        {
            Rank.Ace   => "A",
            Rank.King  => "K",
            Rank.Queen => "Q",
            Rank.Jack  => "J",
            Rank.Ten   => "10",
            _          => ((int)card.Rank).ToString()
        };

        return $"{rankStr}{suitSymbol}";
    }


    public static string ToHandString(this IEnumerable<Card> hand)
    {
        return string.Join("  ", hand.Select(c => c.ToSymbol()));
    }

    
    public static void Deconstruct(this List<Card> hand, out Card highest, out Card lowest)
    {
        highest = hand.OrderByDescending(c => c.Rank).First();
        lowest  = hand.OrderBy(c => c.Rank).First();
    }

    
    public static T GetStrongest<T>(this IEnumerable<T> source, System.Func<T, int> strengthSelector)
        where T : class
    {
        T best = null;
        int bestStrength = int.MinValue;

        foreach (var item in source)
        {
            int strength = strengthSelector(item);
            if (strength > bestStrength)
            {
                best = item;
                bestStrength = strength;
            }
        }

        return best;
    }
}