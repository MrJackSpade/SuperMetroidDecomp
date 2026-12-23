using Engine.Actors;
using Engine.Core;
using Engine.Ui;
using Game.Data;
using Godot;
using Rebirth.Json;

namespace Game.Assists;

/// <summary>
/// What a tester has asked of the game to make it easier to try: the old game's tester's options. None of it is the
/// cartridge's, and with all of it off the game plays as the cartridge does.
/// </summary>
/// <remarks>
/// It is written as it was before the game wrote its own JSON (#4793), with names as the code declares them, so that the
/// settings testers hold read as they did; a value an older file holds that the game no longer has is passed over.
/// </remarks>
[JsonSerializable]
[JsonNaming(JsonCase.Pascal)]
[JsonTolerant]
[Rebirth.Shared.NotForMods("The tester's own settings, kept on the device.")]
public sealed partial class AssistSettings
{
    /// <summary>
    /// Whatever hurts Samus takes its usual energy, but energy that would be gone is left at one; a shinespark does not
    /// end for want of energy and goes on costing her down to one.
    /// </summary>
    public bool Invincible { get; set; }

    /// <summary>Each kind of ammunition she can hold any of never stays at none.</summary>
    public bool AmmoNeverRunsOut { get; set; }

    /// <summary>She is given everything there is to collect, full, as a game begins or is loaded and as this is switched on.</summary>
    public bool GrantsAllEquipment { get; set; }

    /// <summary>The way down to Tourian is open in the statues' hall, with no boss counted beaten.</summary>
    public bool TourianOpen { get; set; }

    /// <summary>A saved game is loaded with its bosses outside Tourian, Shaktool's path and all five eye doors as they were before she met them.</summary>
    public bool ResetsBossesOnLoad { get; set; }

    /// <summary>An escape's countdown runs as usual down to one second and stays there.</summary>
    public bool CountdownHolds { get; set; }

    /// <summary>What the maps show beyond what she has explored and found.</summary>
    public MapReveal MapReveal { get; set; }
}

/// <summary>
/// The tester's assists: the settings (<see cref="AssistSettings"/>), kept in a file of their own outside any save
/// and outside the game's options, and what each of them does that is not one line where it is asked. The title's
/// demos and the opening's scenes of play are played unassisted, whatever is set.
/// </summary>
public sealed class TesterAssists : PlayAssists
{
    /// <summary>The energy, the reserve and the ammunition a full inventory holds.</summary>
    private static readonly (string Amount, int Most)[] FullAmounts =
    [
        (Amounts.Energy, 1499), (Amounts.ReserveEnergy, 400), (Amounts.Missiles, 230), (Amounts.SuperMissiles, 50), (Amounts.PowerBombs, 50),
    ];

    /// <summary>Everything a full inventory has, each switched on but the spazer, which the plasma beam shuts out.</summary>
    private static readonly string[] FullEquipment =
    [
        Equipment.VariaSuit, Equipment.GravitySuit, Equipment.MorphBall, Equipment.Bombs, Equipment.SpringBall, Equipment.ScrewAttack,
        Equipment.HiJumpBoots, Equipment.SpaceJump, Equipment.SpeedBooster, Equipment.GrappleBeam, Equipment.XrayScope,
        Equipment.ChargeBeam, Equipment.IceBeam, Equipment.WaveBeam, Equipment.Spazer, Equipment.PlasmaBeam, Equipment.ReserveTank,
    ];

    /// <summary>The kinds of ammunition kept from running out.</summary>
    private static readonly string[] Ammunition = [Amounts.Missiles, Amounts.SuperMissiles, Amounts.PowerBombs];

    /// <summary>The eye doors a reset closes again, by the fact each one's eye is remembered destroyed under.</summary>
    private static readonly string[] EyeDoors =
    [
        "kraid_eye_door_eye_door_facing_left", "lower_norfair_farming_eye_door_facing_right", "basement_eye_door_facing_left",
        "the_precious_eye_door_facing_right", "tourian_eye_door_eye_door_facing_left",
    ];

    /// <summary>The least an escape's countdown is left at while it is held, in hundredths of a second.</summary>
    public const int CountdownHeldAt = 100;

    /// <summary>Settings with everything off, which hold while a demo or the opening is played.</summary>
    private static readonly AssistSettings Unassisted = new();

    /// <summary>The file the settings are kept in, on the device and not with the game.</summary>
    private readonly string _file = PlayerFiles.PathOf("debug.json");

    /// <summary>The assists, with the settings last kept, or with everything off when none were.</summary>
    /// <exception cref="InvalidDataException">The file of settings cannot be read.</exception>
    public TesterAssists()
        : this(readsKept: true)
    {
    }

    /// <summary>
    /// The assists with everything off, whatever settings were kept: for play that has to go as the cartridge's went,
    /// as a recording played back does.
    /// </summary>
    public static TesterAssists Off() => new(readsKept: false);

    /// <summary>The assists, with the settings kept or with everything off.</summary>
    /// <param name="readsKept">Whether the settings last kept are read, where there is a file of them.</param>
    /// <exception cref="InvalidDataException">The file of settings cannot be read.</exception>
    private TesterAssists(bool readsKept)
        : base(Ammunition)
    {
        if (!readsKept || !File.Exists(_file))
            return;
        try
        {
            Settings.Deserialize(File.ReadAllText(_file));
        }
        catch (JsonReadException exception)
        {
            throw new InvalidDataException($"The tester's settings in {_file} cannot be read: {exception.Message}", exception);
        }
    }

    /// <summary>What the tester has set, which the menu changes.</summary>
    public AssistSettings Settings { get; } = new();

    /// <summary>
    /// What holds now: the tester's settings, or nothing at all while one of the title's demos or the opening is
    /// played, which are played unassisted.
    /// </summary>
    /// <param name="session">The session asked whether it plays a recording.</param>
    public AssistSettings Now(GameSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        return Game.Settings.CartridgePlay.PlaysRecording(session) ? Unassisted : Settings;
    }

    /// <summary>Keeps the settings as they now are.</summary>
    public void Save()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_file) ?? ".");
        File.WriteAllText(_file, Settings.Serialize());
    }

    /// <summary>
    /// Gives Samus everything there is to collect, full, and counts every item's place as taken, so that nothing of it
    /// lies in the rooms to be taken twice.
    /// </summary>
    /// <param name="session">The session whose player is given it and whose progress counts the places taken.</param>
    public static void GrantEquipment(GameSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        Inventory inventory = session.Player.Inventory;
        foreach (string equipment in FullEquipment)
        {
            inventory.Grant(equipment);
            inventory.Switch(equipment, on: equipment != Equipment.Spazer);
        }

        foreach ((string amount, int most) in FullAmounts)
        {
            inventory.SetCapacity(amount, most);
            inventory.Fill(amount);
        }

        foreach (string location in session.WorldIndex.ItemTypes.Keys)
            session.Progress.Record(location);
    }

    /// <summary>What a game newly begun is given: the full inventory, when that is asked.</summary>
    /// <param name="session">The session the game has just begun in.</param>
    public void AfterNewGame(GameSession session)
    {
        if (Settings.GrantsAllEquipment)
            GrantEquipment(session);
    }

    /// <summary>
    /// What a saved game just loaded is given, before any room is made from it: its bosses back, when that is asked,
    /// and the full inventory, when that is.
    /// </summary>
    /// <param name="session">The session the game was loaded into, whose progress the bosses are forgotten from.</param>
    public void AfterLoad(GameSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        if (Settings.ResetsBossesOnLoad)
        {
            // Every boss but Tourian's, Shaktool's path and the five eye doors.
            foreach (string boss in Bosses.All)
            {
                if (boss != Bosses.MotherBrain)
                    session.Progress.Forget(Bosses.Defeated(boss));
            }

            session.Progress.Forget(StoryEvents.ShaktoolClearedPath);
            foreach (string door in EyeDoors)
                session.Progress.Forget(door);
        }

        if (Settings.GrantsAllEquipment)
            GrantEquipment(session);
    }

    /// <inheritdoc/>
    protected override bool KeepsEnergy(GameSession session) => Now(session).Invincible;

    /// <inheritdoc/>
    protected override bool KeepsAmmo(GameSession session) => Now(session).AmmoNeverRunsOut;
}
