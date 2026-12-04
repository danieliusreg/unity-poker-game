using System;
using System.Collections.Generic;
using System.Linq;

public class Deck
{   


    //naudojama system.collections.generic, nes reikia List<Card> tipo kintamojo
    private List<Card> cards;

    public Deck()
    {
        cards = new List<Card>();
        foreach (Suit suit in Enum.GetValues(typeof(Suit)))
        {
            foreach (Rank rank in Enum.GetValues(typeof(Rank)))
            {
                cards.Add(new Card(suit, rank));
            }
        }
    }

    public Card DrawCard()
    {
        var card = cards[0];
        cards.RemoveAt(0);
        return card;
    }   

    public void Shuffle()
    {
        var random = new Random();
        for (int i = cards.Count - 1; i > 0; i--)
        {
            int j = random.Next(0, i + 1);
            var temp = cards[i];
            cards[i] = cards[j];
            cards[j] = temp;
        }
    }
}