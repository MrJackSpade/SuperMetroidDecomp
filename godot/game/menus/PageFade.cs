namespace Game.Menus;

/// <summary>
/// How a screen's pages fade as they turn: in <paramref name="Levels"/> levels, the page turned from darkening a level
/// once <paramref name="OutWait"/> updates have passed after each, and the page turned to, put in place over one black
/// update, brightening a level once <paramref name="Wait"/> have.
/// </summary>
public readonly record struct PageFade(int Levels, int Wait, int OutWait)
{
    /// <summary>How many updates the page turned from takes to darken.</summary>
    public int OutUpdates => Levels * (OutWait + 1);

    /// <summary>How many updates the page turned to takes to brighten.</summary>
    public int InUpdates => Levels * (Wait + 1);
}
