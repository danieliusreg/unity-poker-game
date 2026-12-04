using System;
using System.Collections.Generic;
using System.Linq;

public enum Suit
{
    Hearts,
    Diamonds,
    Clubs,
    Spades
}

public enum Rank
{
    Two = 2,
    Three,
    Four,
    Five,
    Six,
    Seven,
    Eight,
    Nine,
    Ten,
    Jack,
    Queen,
    King,
    Ace
}

public sealed class Card : IComparable<Card>, IEquatable<Card>, IFormattable        //IComparable<Card> - leidžia palyginti kortas pagal rank, 
                                                                                    // IEquatable<Card> - leidžia patikrinti ar dvi kortos yra lygios,
                                                                                    //  IFormattable - leidžia formatuoti kortų išvaizdą
                                                                                    // sealed - reiškia, kad šią klasę negalima paveldėti, tai yra, negalima sukurti kitos klasės,
{
    public Suit Suit { get; }
    public Rank Rank { get; }

    public Card(Suit Suit, Rank Rank)
    {
        this.Suit = Suit;
        this.Rank = Rank;
    }

    public override string ToString()
    {
        return $"{Rank} of {Suit}";
    }

    public int CompareTo(Card? other)
    {
        if (other == null) return 1;
        return this.Rank.CompareTo(other.Rank);
    }

    public bool Equals(Card? other)
    {
        if (other == null) return false;
        return this.Rank == other.Rank && this.Suit == other.Suit;
    }

    public string ToString(string? format, IFormatProvider? formatProvider)
    {
        if (string.IsNullOrEmpty(format))
            return ToString();

        return format switch
        {
            "short" => $"{Rank}{Suit.ToString()[0]}",
            _ => ToString()
        };
    }

    public void Deconstruct(out Suit suit, out Rank rank)       //Deconstruct metodas leidžia išskleisti kortos savybes į atskirus kintamuosius, pvz.: var (suit, rank) = card;
    {
        suit = Suit;
        rank = Rank;
    }

    public static bool operator >(Card a, Card b)       // Overload operatorius, leidžiantis palyginti kortas naudojant > operatorių, pvz.: if (card1 > card2) { ... }
    {
        return a.Rank > b.Rank;
    }

    public static bool operator <(Card a, Card b)
    {
        return a.Rank < b.Rank;
    }

    public static bool operator ==(Card? a, Card? b)
    {
        if (ReferenceEquals(a, b)) return true;
        if (a is null || b is null) return false;
        return a.Equals(b);
    }

    public static bool operator !=(Card a, Card b)
    {
        return !a.Equals(b);
    }

    public override bool Equals(object? obj)       
    {
        return obj is Card card && Equals(card);    // is operatorius patikrina ar obj yra Card tipo objektas, o jei taip, tai iškviečia Equals metodą, kad patikrintų ar kortos yra lygios
                                                    // obj is Card card - tai pattern matching, kuris patikrina ar obj yra Card tipo objektas, ir jei taip, tai priskiria jį kintamajam card, kurį galima naudoti Equals metode
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Rank, Suit);
    }
        
}