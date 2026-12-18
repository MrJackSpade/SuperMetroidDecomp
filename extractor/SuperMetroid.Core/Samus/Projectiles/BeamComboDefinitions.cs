namespace SuperMetroid.Core.Samus.Projectiles;

/// <summary>The special beam attacks' sizes, speeds, turns, lifetimes and sounds.</summary>
public static partial class BeamComboDefinitions
{
    /// <summary>The sound each special beam attack starts with.</summary>
    internal static readonly IdentityTable<SamusComboKind, SoundEffectId> ActivationSounds = new(new Dictionary<SamusComboKind, SoundEffectId>
    {
        [SamusComboKind.Wave] = SamusSound.WaveSpecialAttack,
        [SamusComboKind.Ice] = SamusSound.IceSpecialAttack,
        [SamusComboKind.Spazer] = SamusSound.SpazerSpecialAttack,
        [SamusComboKind.Plasma] = SamusSound.PlasmaSpecialAttack,
    });
}
