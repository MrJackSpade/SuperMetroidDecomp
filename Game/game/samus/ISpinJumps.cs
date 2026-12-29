namespace Game;

/// <summary>One who spins through the air, asked whether they do now by what answers a spin.</summary>
public interface ISpinJumps
{
    /// <summary>Whether they are in a spin jump.</summary>
    bool IsSpinJumping { get; }

    /// <summary>Whether they spin in the air: in a spin jump, or off a wall.</summary>
    bool IsSpinningInTheAir { get; }

    /// <summary>Whether they are in a spin jump that sounds as a space jump.</summary>
    bool IsSpaceJumping { get; }
}
