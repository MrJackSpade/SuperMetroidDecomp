using Engine.Core;
using Engine.Input;

namespace Game;

/// <summary>
/// The Spacetime Beam's warp gathering (#4623, the owner's design): everything stops, play held beneath where it stood
/// and none of it stepped, while space pinches in about Samus (<see cref="SpacetimePinch"/>) for a second; then the
/// warp begins.
/// </summary>
public partial class SpacetimeFold : GameMode
{
    /// <summary>How many updates the gathering lasts before the warp.</summary>
    public const int Updates = 60;

    private readonly PlayingMode _playing;
    private readonly Func<GameMode> _warp;
    private int _gathered;

    /// <summary>The gathering over <paramref name="playing"/>, after which <paramref name="warp"/> gives the warp.</summary>
    public SpacetimeFold(PlayingMode playing, Func<GameMode> warp)
    {
        ArgumentNullException.ThrowIfNull(playing);
        ArgumentNullException.ThrowIfNull(warp);
        _playing = playing;
        _warp = warp;
    }

    /// <inheritdoc/>
    public override GameMode? Keeps => _playing;

    /// <summary>How far the gathering has come, from nought as it begins to one as the warp begins.</summary>
    public float Gathered => (float)_gathered / Updates;

    /// <inheritdoc/>
    public override GameMode Step(GameInput input) => ++_gathered >= Updates ? _warp() : this;
}
