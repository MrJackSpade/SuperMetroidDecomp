using Engine.Actors.Components;
using Engine.Core;
using Engine.Shared;
using Engine.Ui;
using Engine.World;
using Godot;
using Engine.Values;

namespace Game;

/// <content>
/// The flair's sounds.
/// </content>
public partial class SamusSuitLight
{
    /// <summary>The flair's sounds, loaded as first heard.</summary>
    private readonly Dictionary<string, AudioStream> _flairSounds = new(StringComparer.Ordinal);

    /// <summary>
    /// The flair's sounds, heard by no flow of play: one as the item rises, and one as each step's pieces come on her,
    /// each step's higher than the one before, the last step's its own.
    /// </summary>
    private void Sound(Samus samus, SuitFlairData flair)
    {
        if (Closed(flair))
            return;
        if (Clock == 1)
            Play(samus, "suit_light_rise", flair.RiseSound, 1);
        for (int step = 0; step < flair.Order.Count; step++)
        {
            if (Progress(flair, step).On != 0)
                continue;
            bool last = step == flair.Order.Count - 1;
            string sound = last && flair.FinaleSound.Length > 0 ? flair.FinaleSound : flair.PieceSound;
            Play(samus, last ? "suit_light_finale" : "suit_light_piece_" + (step % 2), sound, 1 + (step * flair.PieceRise));
        }
    }

    private void Play(Samus samus, string channel, string sound, float pitch)
    {
        if (sound.Length == 0)
            return;
        GameSession session = samus.Room.Session;
        if (!_flairSounds.TryGetValue(sound, out AudioStream? stream))
            _flairSounds[sound] = stream = session.Content.LoadSound($"{session.Definition.SoundFolder}/{sound}.ogg");
        session.Sounds.PlayMade(channel, stream, pitch: Math.Max(pitch, 0.1f));
    }
}
