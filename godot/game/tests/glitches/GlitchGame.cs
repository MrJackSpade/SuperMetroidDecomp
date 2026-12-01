using Engine.Core;
using Engine.World;

namespace Game.Tests.Glitches;

/// <summary>
/// The game as a glitch check begins it: the game's own definition, with play begun at once in the room the check
/// names, Samus arriving at its place, and none of the tester's assists, whatever they last kept.
/// </summary>
public partial class GlitchGame : SuperMetroid
{
    private string _room = "";
    private RoomEntry? _entry;

    /// <summary>The definition <paramref name="game"/>, everything it was given kept, with play begun in <paramref name="room"/> as <paramref name="entry"/> says.</summary>
    public static GlitchGame Of(GameDefinition game, string room, RoomEntry entry)
    {
        GlitchGame glitch = DefinitionCopy.Into(game, new GlitchGame());
        (glitch._room, glitch._entry) = (room, entry);
        return glitch;
    }

    /// <summary>Play, at once, in the room the check names.</summary>
    public override GameMode CreateFirstMode() =>
        new PlayingMode(_room, _entry ?? throw new InvalidOperationException("The glitch check names no room to begin in."));

    /// <summary>A check plays as the cartridge plays: with none of the tester's assists.</summary>
    protected override Assists.TesterAssists CreateAssists() => Assists.TesterAssists.Off();
}
