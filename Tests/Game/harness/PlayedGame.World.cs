using Engine.Actors;
using Engine.Configuration;
using Engine.Core;
using Engine.Shared;
using Engine.Tests;
using Engine.Ui;
using Engine.World;
using Game.Assists;
using Game.Data;
using Game.Settings;
using Godot;

namespace Game.Tests;

/// <content>What a check changes of the game: the room, what Samus has, the settings, and what it puts in the room.</content>
public abstract partial class PlayedGame
{
    /// <summary>Puts Samus in <paramref name="room"/>, come in by <paramref name="entry"/>.</summary>
    /// <param name="room">The room's scene. The game plays on first until it is in play.</param>
    /// <param name="entry">The name of the room's entry she stands at.</param>
    /// <param name="facing">The way she faces as she comes in.</param>
    /// <returns>The room now played.</returns>
    public Room Enter(string room, string entry, Facing facing = Facing.Right)
    {
        UntilInPlay();
        var playing = (PlayingMode)Session.Mode;
        Play(_ => playing.ChangeRoom(room, new RoomEntry(entry, PixelVelocity.Zero, facing)));
        return playing.Room;
    }

    /// <summary>
    /// Lays the world out as authored, but with <paramref name="objectives"/> for its game's objectives and
    /// <paramref name="escape"/> for its escape (<see cref="WorldLayout.Objectives"/>, <see cref="LaidEscape"/>), as a
    /// randomizer game lays them.
    /// </summary>
    /// <param name="objectives">The objectives; null for the game's own.</param>
    /// <param name="escape">The escape; null for the game's own.</param>
    public void LayOutAsAuthored(IReadOnlyList<LayoutObjective>? objectives = null, LaidEscape? escape = null)
    {
        WorldIndex index = Session.WorldIndex;
        Session.UseLayout(index.Laid(index.Authored.Leads, index.Authored.Items, index.Authored.Places, new Dictionary<string, Vector2I>(),
            objectives: objectives, added: escape?.AsAdded()));
    }

    /// <summary>
    /// Changes the player's settings, as a menu's row does, and has what is shown go by it at once.
    /// </summary>
    /// <param name="change">Sets those it changes.</param>
    public void Set(Action<PlayerChoices> change)
    {
        Play(session =>
        {
            change(new PlayerChoices(session.Configuration));
            ShownSettings.Apply(session);
        });
    }

    /// <summary>Installs a mod made of <paramref name="files"/> beside those played with, and lays it over the game at once.</summary>
    /// <param name="files">The mod's files (<see cref="MadeMod.Install"/>); a second mod needs a <c>mod.json</c> with an id of its own, or it takes the first's place.</param>
    public void InstallMade(params (string Path, string Text)[] files)
    {
        MadeMod.Install(Session.Mods, files);
        Play(static session => session.LayMods());
    }

    /// <summary>Gives Samus each of <paramref name="equipment"/>, switched on, with no message or fanfare.</summary>
    /// <param name="equipment">The equipment's names, the game's (<see cref="Data.Equipment"/>) or a mod's own.</param>
    public void Give(params string[] equipment)
    {
        foreach (string each in equipment)
            Session.Player.Inventory.Grant(each);
    }

    /// <summary>Gives Samus all the game's equipment.</summary>
    public void GiveAllEquipment() => TesterAssists.GrantEquipment(Session);

    /// <summary>Gives Samus room for <paramref name="most"/> of each of <paramref name="amounts"/>, and fills it.</summary>
    /// <param name="most">How many she can hold of each.</param>
    /// <param name="amounts">What is counted, the game's (<see cref="Data.Amounts"/>) or a mod's own.</param>
    public void Fill(int most, params string[] amounts)
    {
        foreach (string amount in amounts)
        {
            Session.Player.Inventory.SetCapacity(amount, most);
            Session.Player.Inventory.Fill(amount);
        }
    }

    /// <summary>Lays one of her Power Bombs by hand, as her own, whatever she is doing; none of hers is spent.</summary>
    /// <param name="at">The bomb's middle, in the room's pixels; null for where she is.</param>
    /// <returns>The bomb, lying still.</returns>
    public PowerBomb LayPowerBomb(PixelPosition? at = null) => LayPowerBomb(Samus, at ?? Samus.Position);

    /// <summary>Lays one of her Power Bombs by hand at <paramref name="at"/>, as her own, whatever she is doing.</summary>
    /// <param name="samus">She whose bomb it is; none of her Power Bombs is spent.</param>
    /// <param name="at">The bomb's middle, in the room's pixels.</param>
    /// <returns>The bomb, lying still.</returns>
    internal static PowerBomb LayPowerBomb(Samus samus, PixelPosition at)
    {
        WeaponStats bomb = samus.Weapons.Named(Arsenal.PowerBomb);
        return samus.Weapons.Launch(samus, bomb, at, PixelVelocity.Zero, bomb.ShotsFor(samus.Inventory, charged: false)[0].Projectile) as PowerBomb
            ?? throw new CheckFailedException("Her Power Bomb is not a power bomb.");
    }

    /// <summary>Plays, a frame drawn each update, until <paramref name="bomb"/>'s blast shows <paramref name="step"/>.</summary>
    /// <param name="bomb">A power bomb laid, its blast not yet past the step.</param>
    /// <param name="step">The step of the blast to stop at, from nought as it goes off; the check fails where it is not reached.</param>
    public void FramesToBlast(PowerBomb bomb, int step)
    {
        for (int update = 0; bomb.BlastShown != step; update++)
        {
            Expect.True(update < 300, $"the blast comes to its step {step}");
            Frames(1);
        }
    }

    /// <summary>A place over the middle of Samus, for what a check puts in the open air.</summary>
    /// <param name="pixels">How far over the top of her body it is.</param>
    public PixelPosition AboveSamus(int pixels = 40)
    {
        PixelRect body = Session.Player.BodyRect;
        return PixelPosition.FromWhole(body.Left + body.Width / 2, body.Top - pixels);
    }

    /// <summary>Plays the effect at <paramref name="file"/> in the room.</summary>
    /// <param name="file">The effect's timeline, by its path among the assets, the game's or a mod's.</param>
    /// <param name="at">Where it plays, in the room's pixels.</param>
    /// <returns>The effect, begun.</returns>
    public Effect PlaceEffect(string file, PixelPosition at) => Placed(Effect.Of(FrameTimeline.Read(Session.Content, file), at), file);

    /// <summary>Launches a shot in the room, at rest and with no one it was fired by.</summary>
    /// <param name="file">The kind of shot, by its path among the assets, the game's or a mod's.</param>
    /// <param name="at">Where it is launched, in the room's pixels.</param>
    /// <param name="hits">Whom it hits.</param>
    /// <returns>The shot, launched.</returns>
    public Projectile PlaceShot(string file, PixelPosition at, HitSide hits = HitSide.Enemies) =>
        Placed(ShotType.Read(Session.Content, file).Launch(at, PixelVelocity.Zero, hits, null, null), file);

    /// <summary>Puts an enemy in the room.</summary>
    /// <param name="file">The enemy's data file, by its path among the assets, the game's or a mod's.</param>
    /// <param name="at">Where it is put, in the room's pixels.</param>
    /// <param name="look">Which of its looks it wears; empty for its usual one.</param>
    /// <returns>The enemy, not yet stepped.</returns>
    public Enemy PlaceEnemy(string file, PixelPosition at, string look = "")
    {
        Enemy enemy = Session.Content.MakeEnemy(file);
        enemy.Look = look.Length > 0 ? look : enemy.Look;
        enemy.Position = at;
        return Placed(enemy, file);
    }

    /// <summary>Leaves in the room what an enemy leaves as it dies.</summary>
    /// <param name="file">The kind of pickup, by its path among the assets, the game's or a mod's.</param>
    /// <param name="at">Where it lies, in the room's pixels.</param>
    /// <returns>The pickup, lying there.</returns>
    public Pickup PlacePickup(string file, PixelPosition at) => Placed(Pickups.Of(PickupType.Read(Session.Content, file), at), file);

    /// <summary>Puts <paramref name="thing"/> in the room, or fails the check where the room has no place for it.</summary>
    /// <typeparam name="T">What it is.</typeparam>
    /// <param name="thing">What is put in.</param>
    /// <param name="file">The file it was made from, which a failure names.</param>
    private T Placed<T>(T thing, string file)
        where T : Node2D
    {
        Expect.True(Room.Spawn(thing), $"the room has a place for {file}");
        return thing;
    }

    /// <summary>Asks for a message, as an item or a station does, and plays until it is shown.</summary>
    /// <param name="message">The message, by name.</param>
    /// <param name="hold">How many updates it stays up before it can be dismissed.</param>
    /// <returns>The message on show, in whichever way the settings have it.</returns>
    public ShownMessage ShowMessage(string message, int hold = 0)
    {
        Session.RequestMessage(message, holdUpdates: hold);
        Until(static session => session.Mode is MessageBoxMode);
        return OnScreen<MessageBox>().Single().Shown ?? throw new CheckFailedException($"No message is shown for \"{message}\".");
    }
}
