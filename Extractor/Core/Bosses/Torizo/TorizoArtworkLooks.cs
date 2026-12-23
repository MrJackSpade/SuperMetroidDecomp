using SuperMetroid.Core.Assets;

namespace SuperMetroid.Core.Bosses.Torizo;

/// <summary>
/// The encounter look a <see cref="TorizoArtworkLook"/> gives the Torizo that shows it (#1761, #2409). Each look's name is
/// its written key, written out in <see cref="TorizoArtworkLookKeys"/>, so renaming a look's identity never changes a name on disk.
/// </summary>
internal static partial class TorizoArtworkLooks
{
    /// <summary>The look of a Torizo's artwork.</summary>
    /// <param name="look">The look named by a cue of the Torizo's body animation.</param>
    extension(TorizoArtworkLook look)
    {
        /// <summary>The look <paramref name="torizo"/> shows when its body animation names this look, by the look's written name.</summary>
        /// <param name="torizo">The encounter whose look it becomes, the Bomb or the Golden Torizo's.</param>
        /// <exception cref="ArgumentOutOfRangeException">The look is no TorizoArtworkLook member.</exception>
        internal EncounterLook Of(EncounterArtwork torizo) => new(torizo, TorizoArtworkLookKeys.Written.Of(look));
    }
}
