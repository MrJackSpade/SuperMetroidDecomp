using Godot;

namespace Engine.World;

/// <summary>
/// A line the view is kept from passing for as long as this holds, on one side (<see cref="Side"/>): from rising above
/// it, at its height, or from going left of it, at its place across. Once the view has followed the player each update
/// it is brought back to the line if it stands past it, and the display shows nothing past it either, however much
/// wider than the view it is. Told to "release", it holds no more; told to "hold", it holds again.
/// </summary>
[Tool]
public partial class ViewStop : Node2D, IPlaced, ITriggerTarget
{
    /// <summary>The side of the line the view is kept from.</summary>
    public enum Way
    {
        /// <summary>Above its height: the view's top is kept at or below it.</summary>
        Above,

        /// <summary>Left of its place across: the view's left is kept at or right of it.</summary>
        Left,
    }

    /// <summary>The side of the line the view is kept from.</summary>
    [Export]
    public Way Side { get; set; } = Way.Above;

    /// <inheritdoc/>
    [Export]
    public Condition? PresentWhen { get; set; }

    /// <summary>Whether it is holding the view right now.</summary>
    public bool IsHolding { get; private set; }

    /// <summary>The line, in room pixels: its height for a stop above, its place across for a stop to the left.</summary>
    public int Line => Mathf.FloorToInt(Side == Way.Above ? Position.Y : Position.X);

    /// <summary>Puts it in its starting state: holding the view.</summary>
    internal void Setup() => IsHolding = true;

    /// <summary>Brings the camera's view back to the line if it stands past it, while this holds.</summary>
    internal void Keep(Camera camera)
    {
        if (!IsHolding)
            return;
        if (Side == Way.Above)
            camera.KeepAtOrBelow(Line);
        else
            camera.KeepAtOrRightOf(Line);
    }

    /// <inheritdoc/>
    public void Triggered(string what)
    {
        IsHolding = what switch
        {
            "hold" => true,
            "release" => false,
            _ => throw new ArgumentException($"A view stop can be told to \"hold\" or \"release\", not \"{what}\".", nameof(what)),
        };
    }
}
