using Engine.Ui;

namespace Game.Enemies;

/// <summary>
/// A part of Kraid that is an enemy of its own, of his group: a spike of his belly or a nail. He finds each through
/// the group and tells it what happens to him that it answers.
/// </summary>
public interface IKraidPart
{
    /// <summary>Takes the colours his parts are in, and shows them.</summary>
    /// <param name="colours">The change of colours Kraid's parts are in, kept until he gives another.</param>
    void ShowColours(ColourChange colours);

    /// <summary>His arm has touched Samus, on the update it does.</summary>
    void ArmTouched();
}
