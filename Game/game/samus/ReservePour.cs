namespace Game;

/// <summary>What one update of pouring reserves into energy came to.</summary>
public enum ReservePour
{
    /// <summary>Something was poured, and more may follow.</summary>
    Poured,

    /// <summary>The pouring is over: she is full or they have run out, and nothing more is poured.</summary>
    Over,
}
