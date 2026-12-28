using System;
using System.Collections.Generic;

/// <summary>A csata egyik résztvevője. Az őrnek a bátorsága fogy, a halottnak az ébersége, de a szabály ugyanaz.</summary>
public class Fighter(int stamina, int maxStamina)
{
    private readonly Dictionary<Status, int> _statuses = [];

    public int MaxStamina => maxStamina;
    public int Stamina { get; private set; } = stamina;
    public int Cover { get; private set; }
    public bool IsOut => Stamina == 0;

    public int this[Status status] => _statuses.GetValueOrDefault(status);

    public void Add(Status status, int amount)
    {
        _statuses[status] = Math.Max(0, this[status] + amount);
    }

    public void AddCover(int amount)
    {
        Cover += amount;
    }

    /// <summary>Mennyi fogyna a másikból, ha most ekkora hatás érné.</summary>
    public int GetDrain(int amount, Fighter target)
    {
        double drain = amount + this[Status.Confident];

        if (this[Status.Confused] > 0)
        {
            drain *= 0.75;
        }

        if (target[Status.Yawning] > 0)
        {
            drain *= 1.5;
        }

        return (int)drain;
    }

    public void Lose(int amount)
    {
        int covered = Math.Min(Cover, amount);
        Cover -= covered;
        Stamina = Math.Max(0, Stamina - (amount - covered));
    }

    public void StartTurn()
    {
        Cover = this[Status.Cozy];
        Stamina = Math.Max(0, Stamina - this[Status.Lullaby]);
        Add(Status.Lullaby, -1);
    }

    public void EndTurn()
    {
        Add(Status.Yawning, -1);
        Add(Status.Confused, -1);
    }
}
