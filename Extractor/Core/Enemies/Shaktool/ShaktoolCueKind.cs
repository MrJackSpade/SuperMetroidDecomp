namespace SuperMetroid.Core.Enemies.Shaktool;

/// <summary>What a cue of the Shaktool's animations does: raise or lower a segment, make its attack, or have every segment resume its own motion.</summary>
internal enum ShaktoolCueKind
{
    /// <summary>Lowers the segment one pixel away from its target angle.</summary>
    Lower,
    /// <summary>Raises the segment one pixel toward its target angle.</summary>
    Raise,
    /// <summary>Every segment resumes its own motion once the head bob or the attack ends.</summary>
    ResumeMotion,
    /// <summary>Moves the segment one pixel away from the way the head points ($AA:D931).</summary>
    Recoil,
    /// <summary>Moves the segment one pixel the way the head points ($AA:D93F).</summary>
    Recover,
    /// <summary>Fires the three orbs of its attack from the head ($AA:D99F).</summary>
    FireOrbs,
}
