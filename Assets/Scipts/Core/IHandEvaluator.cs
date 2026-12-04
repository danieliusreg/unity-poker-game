using System;
using System.Collections.Generic;
using System.Linq;

public interface IHandEvaluator         // interface, kuri apibrėžia metodą Evaluate, kuris priima kortų sąrašą ir grąžina jų rank'ą, pvz.: HandRank rank = handEvaluator.Evaluate(hand);
{
    HandRank Evaluate(List<Card> hand);
}