using Engine.Actors;
using Engine.Collision;
using Engine.Content;
using Engine.Mods;

namespace Game.Enemies;

/// <summary>
/// A Space Pirate of any kind. What Samus and her shots meet of one is not one box about its middle but the boxes of
/// the picture it shows: a narrow one down its body and a small one where its claw is, or one box in a somersault.
/// </summary>
/// <remarks>
/// Its data's "poses" (<see cref="ColliderPoses"/>) place its hurtboxes "Part1" and "Part2" by picture, and each step
/// of its timelines begins with the cue "pose:" and the picture's name, which the engine's enemy takes. A picture the
/// cartridge gives no boxes is a pose with none: nothing meets the pirate while it shows. What is left here is the
/// values the three kinds of pirate share.
/// </remarks>
[ModOverridable]
public abstract partial class SpacePirate : Enemy
{
    /// <inheritdoc/>
    public override SpacePirateValues Values => (SpacePirateValues)base.Values;

    /// <inheritdoc/>
    protected override SpacePirateValues NewValues() => new();

    /// <inheritdoc/>
    protected override void ReadValues(ContentLibrary content)
    {
        base.ReadValues(content);
        PoseColliders = ColliderPoses.From(Values.Poses, this);
    }
}
