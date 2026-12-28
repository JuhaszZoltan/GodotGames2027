using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>A megrendelő kosara: miből mennyi hiányzik még.</summary>
public class Basket(Order order)
{
    private const string AnyPattern = "any";

    private readonly Dictionary<string, int> _missing = new(order.Wanted);

    public IReadOnlyDictionary<string, int> Missing => _missing;

    public bool IsFull => _missing.Values.All(count => count == 0);

    public void Add(List<Sock> socks)
    {
        foreach (string pattern in order.Wanted.Keys)
        {
            int count = socks.Count(sock => pattern == AnyPattern || sock.Pattern == pattern);
            _missing[pattern] = Math.Max(0, _missing[pattern] - count);
        }
    }

    public bool Needs(Sock sock)
    {
        return _missing.GetValueOrDefault(sock.Pattern) > 0 || _missing.GetValueOrDefault(AnyPattern) > 0;
    }
}
