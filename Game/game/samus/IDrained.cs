namespace Game;

/// <summary>One whose life may be drained out of them, by a Metroid or a beam: what drains them has them show it, and lets them go.</summary>
public interface IDrained
{
    /// <summary>What a drain is lessened by: what they wear against it, 1 for nothing.</summary>
    int SuitDivisor { get; }

    /// <summary>Whether what drains them keeps their scope from them.</summary>
    bool ScopeWithheld { set; }

    /// <summary>Has them flash as they are drained, or ends it.</summary>
    /// <param name="held">Whether they flash, until told otherwise.</param>
    void SetDrainFlash(bool held);

    /// <summary>Takes one of what they carry, whether any is left or not.</summary>
    /// <param name="amount">What is taken one of, by its name among their amounts: missiles, say.</param>
    void LoseOneToDrain(string amount);

    /// <summary>Holds them in a beam, able to stand afterwards or not.</summary>
    /// <param name="canStand">Whether they have the strength to get up once the beam has let them go.</param>
    void PinInBeam(bool canStand);

    /// <summary>Whether they are drained now.</summary>
    bool IsDrained { get; }

    /// <summary>Puts one who is drained in a pose; one who is not is left as they are.</summary>
    /// <param name="pose">The pose.</param>
    void PoseDrained(DrainedState.Pose pose);

    /// <summary>
    /// Leaves them drained in a pose: one drained already is put in it, and one who had got up is drained again, what
    /// they were doing going on moving them beneath it.
    /// </summary>
    /// <param name="pose">The pose.</param>
    void BeDrainedIn(DrainedState.Pose pose);

    /// <summary>Whether one who is drained has the strength to get up; false for one who is not drained.</summary>
    bool CanStandDrained { get; }

    /// <summary>Lets one pinned in a beam go from it; one who is not drained is left as they are.</summary>
    void LetGoFromBeam();

    /// <summary>Has one who is drained glow with every colour in turn, each held for an update.</summary>
    void BeginDrainedGlow();

    /// <summary>Has each colour of the glow held an update longer, up to a most.</summary>
    /// <param name="most">The most updates a colour is held.</param>
    void SlowDrainedGlow(int most);

    /// <summary>Ends the glow of one who is drained.</summary>
    void EndDrainedGlow();

    /// <summary>Lets them fall on their knees, able to stand afterwards or not.</summary>
    /// <param name="canStand">Whether they have the strength to get up from there when they try.</param>
    void LetFallDrained(bool canStand);
}
