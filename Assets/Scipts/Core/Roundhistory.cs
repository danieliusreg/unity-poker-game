using System;
using System.Collections;
using System.Collections.Generic;

public class RoundEvent
{
    public string Message { get; }
    public GameState State { get; }

    public RoundEvent(string message, GameState state)
    {
        Message = message;
        State = state;
    }
}

// IEnumerable<T> + IEnumerator<T> + ICloneable implementacija

public class RoundHistory : IEnumerable<RoundEvent>, ICloneable
{
    private List<RoundEvent> events = new List<RoundEvent>();

    public void AddEvent(string message, GameState state)
    {
        events.Add(new RoundEvent(message, state));
    }

    public void Clear()
    {
        events.Clear();
    }

    public int Count => events.Count;

    // IEnumerable<RoundEvent>
    public IEnumerator<RoundEvent> GetEnumerator()
    {
        return events.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    // ITERATORIUS su yield 
    public IEnumerable<RoundEvent> GetLastEvents(int count)
    {
        int start = System.Math.Max(0, events.Count - count);
        for (int i = start; i < events.Count; i++)
        {
            yield return events[i];
        }
    }

    public IEnumerable<RoundEvent> GetEventsByState(GameState state)
    {
        foreach (var e in events)
        {
            if (e.State == state)
                yield return e;
        }
    }

    // ICloneable
    public object Clone()
    {
        var copy = new RoundHistory();
        foreach (var e in events)
        {
            copy.AddEvent(e.Message, e.State);
        }
        return copy;
    }

    public RoundHistory CloneTyped() => (RoundHistory)Clone();
}