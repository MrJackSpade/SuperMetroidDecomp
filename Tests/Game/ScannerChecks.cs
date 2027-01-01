using Engine.Actors;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Engine.World;
using Game.Data;
using Rebirth.Values.Game;

namespace Game.Tests;

/// <summary>
/// The scanner, which is none of the cartridge's: it reads the creature its beam rests on, the X-ray scope takes its place and reads them too
/// for a Samus who found it, and the doorway to its room is there only while play is not held to the cartridge's.
/// </summary>
public sealed class ScannerChecks
{
    private const string Stairs = "rooms/ceres/magnet_stairs.room", Reading = "rooms/brinstar/dachora.room", Fact = "scanned_zeela";

    /// <summary>With the scanner a creature held in the beam is scanned, once for good, and nothing of the room's blocks is seen.</summary>
    [Check]
    public void TheScannerScansACreatureAndSeesNoBlocks()
    {
        using ModPlaying play = Looking(Equipment.Scanner);
        Expect.True(play.Session.Progress.Has(Fact), "the Zeela is scanned");
        Expect.False(Her(play).Xray!.SeesBlocks, "the scanner sees the room's blocks");
    }

    /// <summary>The X-ray scope takes the scanner's place among her items, sees the room's blocks and scans as the scanner did.</summary>
    [Check]
    public void TheXrayScopeTakesTheScannersPlaceAndScans()
    {
        using ModPlaying play = Looking(Equipment.Scanner, Equipment.XrayScope);
        Expect.False(Her(play).HandItems.ContainsKey(Equipment.Scanner), "the scanner can still be chosen");
        Expect.True(Her(play).HandItems.ContainsKey(Equipment.XrayScope), "the scope can be chosen");
        Expect.True(Her(play).Xray!.SeesBlocks, "the scope sees the room's blocks");
        Expect.True(play.Session.Progress.Has(Fact), "the Zeela is scanned");
    }

    /// <summary>The soldier lying dead outside Kraid's room, a thing of the room's and no enemy, is scanned as a creature is.</summary>
    [Check]
    public void TheDeadSoldierIsScanned()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        new PlayerChoices(play.Session.Configuration).TasSync = false;
        play.Enter("rooms/brinstar/kraid_eye_door.room", "ToKraid");
        Her(play).Inventory.Grant(Equipment.Scanner);
        foreach (Enemy each in play.Session.RoomInPlay!.Enemies.ToList())
            play.Session.RoomInPlay!.Remove(each);
        play.Run(60);
        Her(play).Position = PixelPosition.FromWhole(430, 411);
        play.Run(10);
        Her(play).Facing = Facing.Left;
        for (int update = 0; update < 120 && play.Session.Mode is PlayingMode; update++)
            play.Session.Step(new GameInput([Actions.UseXray], []));
        Expect.True(play.Session.Progress.Has("scanned_fallen_federation_soldier"), $"the soldier is scanned from {Her(play).Position}");
    }

    /// <summary>For a Samus who never found the scanner the X-ray scope scans nothing.</summary>
    [Check]
    public void TheXrayScopeAloneScansNothing()
    {
        using ModPlaying play = Looking(Equipment.XrayScope);
        Expect.True(Her(play).Xray!.SeesBlocks, "the scope sees the room's blocks");
        Expect.False(play.Session.Progress.Has(Fact), "the Zeela is scanned");
    }

    /// <summary>The scanner chosen as she comes by the scope is the scope from then on.</summary>
    [Check]
    public void TheScannerChosenBecomesTheScope()
    {
        using ModPlaying play = In(Reading, Equipment.Scanner);
        play.Session.Step(new GameInput([Actions.ItemSelect], [Actions.ItemSelect]));
        play.Session.Step(new GameInput([], []));
        Expect.Equal(Equipment.Scanner, Her(play).Armed(), "what is chosen");
        Her(play).Inventory.Grant(Equipment.XrayScope);
        play.Session.Step(new GameInput([], []));
        play.Session.Step(new GameInput([], []));
        Expect.Equal(Equipment.XrayScope, Her(play).Armed(), "what is chosen once she has the scope");
    }

    /// <summary>The doorway off the stairs is open rock to walk into, and under TAS SYNC it is the cartridge's own wall, with no sliding door before it.</summary>
    [Check]
    public void TheDoorwayIsThereOnlyWhilePlayIsNotHeld()
    {
        foreach (bool held in new[] { false, true })
        {
            using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
            new PlayerChoices(play.Session.Configuration).TasSync = held;
            play.Enter(Stairs, "ToFallingTile");
            play.Run(2);
            Room room = play.Session.RoomInPlay!;
            Expect.Equal(held, room.Terrain.IsSolidIn(new PixelRect(20, 340, 1, 1), Engine.Collision.SlopeTreatment.Wall), $"with TAS SYNC {held}, whether the wall is whole");
            Expect.Equal(!held, room.GetNodeOrNull("ScannerDoor") is not null, $"with TAS SYNC {held}, whether the sliding door is there");
        }
    }

    /// <summary>Everything the scan log shows is there: each creature read has an entry, and each entry its name, its text, its pictures and the words of its attacks.</summary>
    [Check]
    public void EveryEntryOfTheLogIsWhole()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        ScannedCreaturesData scans = play.Session.Content.Data<ScannedCreaturesData>("samus/scanned_creatures.json");
        Expect.Equal("", string.Join(", ", scans.Creatures.Values.Distinct().Where(entry => !scans.Entries.ContainsKey(entry))), "the creatures read that have no entry");
        IEnumerable<string> words = scans.Entries.SelectMany(static entry => new[] { "scan_name_" + entry.Key, "scan_text_" + entry.Key }.Concat((entry.Value.Attacks ?? []).Keys.Select(static attack => "scan_attack_" + attack)));
        Expect.Equal("", string.Join(", ", words.Distinct().Where(name => !play.Session.Text.Has(name))), "the words the entries lack");
        words = scans.Items.SelectMany(static item => new[] { item.Value.Name!, "scan_text_" + item.Key }.Concat((item.Value.Figures ?? []).Keys.Select(static figure => "scan_figure_" + figure)));
        Expect.Equal("", string.Join(", ", words.Distinct().Where(name => !play.Session.Text.Has(name))), "the words the power-ups lack");
        Expect.Equal("", string.Join(", ", scans.Items.Values.Select(static item => item.HadWith!).Where(static had => !Equipment.All.Contains(had) && !Amounts.All.Contains(had))), "what the power-ups are had with that is nothing of hers");
        foreach (string picture in scans.Entries.Values.Concat(scans.Items.Values).SelectMany(static entry => entry.Pieces).Select(static piece => piece.Picture).Distinct())
            Expect.True(play.Session.Content.LoadTexture(picture).GetWidth() > 0, picture);
    }

    /// <summary>R comes from the equipment to the scan log with the scanner, and to the map without it or under TAS SYNC, as the cartridge's buttons do.</summary>
    [Check]
    public void TheLogIsAPageForASamusWithTheScannerAlone()
    {
        Expect.True(HasLog(held: false, Equipment.Scanner), "with the scanner");
        Expect.True(HasLog(held: false, Equipment.Scanner, Equipment.XrayScope), "with the scope in its place");
        Expect.False(HasLog(held: false, Equipment.XrayScope), "with the scope alone");
        Expect.False(HasLog(held: true, Equipment.Scanner), "under TAS SYNC");
    }

    /// <summary>Whether the scan log shows at one of three presses of R on the pause screen.</summary>
    private static bool HasLog(bool held, params string[] equipment)
    {
        using ModPlaying play = In(Reading, equipment);
        new PlayerChoices(play.Session.Configuration).TasSync = held;
        for (int update = 0; update < 200 && play.Session.Mode is not PauseScreen { Doing: PauseScreen.Phase.InUse }; update++)
            play.Session.Step(new GameInput([GameAction.Pause], update == 0 ? [GameAction.Pause] : []));
        for (int page = 0; page < 3; page++)
        {
            if (play.Session.Mode is not PauseScreen paused)
                return false;
            if (paused.FindChild("Log", recursive: true, owned: false) is not null)
                return true;
            for (int update = 0; update < 90; update++)
                play.Session.Step(update < 10 ? new GameInput([Actions.MenuPageRight], update == 0 ? [Actions.MenuPageRight] : []) : new GameInput([], []));
        }

        return false;
    }

    /// <summary>Play in <paramref name="room"/> with TAS SYNC off, Samus having <paramref name="equipment"/>.</summary>
    private static ModPlaying In(string room, params string[] equipment)
    {
        var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        new PlayerChoices(play.Session.Configuration).TasSync = false;
        play.Enter(room, "ToGreenBrinstarMainShaft");
        foreach (string item in equipment)
            Her(play).Inventory.Grant(item);
        play.Run(60);
        return play;
    }

    /// <summary>Such play once she has looked at a Zeela, alone in the room and kept straight ahead of her, for longer than it takes to scan it.</summary>
    private static ModPlaying Looking(params string[] equipment)
    {
        ModPlaying play = In(Reading, equipment);
        Room room = play.Session.RoomInPlay!;
        foreach (Enemy each in room.Enemies.ToList())
            room.Remove(each);
        Enemy zeela = room.Content.MakeEnemy("enemies/zeela.json");
        room.Spawn(zeela);
        Her(play).Facing = Facing.Right;
        for (int update = 0; update < 120 && play.Session.Mode is PlayingMode; update++)
        {
            zeela.Position = PixelPosition.FromWhole(Her(play).Position.X.Whole + 60, Her(play).Position.Y.Whole - 16);
            play.Session.Step(new GameInput([Actions.UseXray], []));
        }

        return play;
    }

    private static Samus Her(ModPlaying play) => (Samus)play.Session.Player;
}
