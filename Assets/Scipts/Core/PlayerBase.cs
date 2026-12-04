using System;
using System.Collections.Generic;
using System.Linq;

public abstract class PlayerBase          // abstrakti klasė, kuri apibrėžia bendras savybes ir metodus žaidėjams
{
    public List<Card> Hand { get; } = new();
    public int Chips { get; set; } = 1000;
    public int CurrentBet { get; set; }
    public bool IsFolded { get; set; }
}