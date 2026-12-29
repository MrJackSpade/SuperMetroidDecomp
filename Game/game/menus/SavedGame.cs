using System.Globalization;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.World;
using Game.Settings;

namespace Game.Menus;

/// <summary>A saved game as the menus speak of it: where it was saved and when, how long it has been played, and what its card says.</summary>
internal sealed record SavedGame(ModernSave Card)
{
    /// <summary>The room it would be taken up in, played behind what is said of it; null where it cannot be.</summary>
    public LiveScene? Scene { get; init; }

    /// <summary>It as a question names it.</summary>
    public string Named => $"{Card.Place} ({(Card.Kind.Length > 0 ? $"{Card.Kind}, " : "")}{Card.Played})";

    /// <summary>The game in <paramref name="slot"/>.</summary>
    public static SavedGame In(GameSession session, int slot)
    {
        DateTime at = session.Saves.SavedAt(slot);
        return Of(session, session.Saves.Read(slot), When(session.Text, at));
    }

    /// <summary>What sets <paramref name="save"/> apart from the game as it is: that its world is laid out anew, and that it is on Hard.</summary>
    private static string KindOf(GameText text, SaveData save)
    {
        string? world = save.Layout is null ? null : text.Get("menus_changed_world");
        return string.Join(", ", new[] { world, HardModeRules.IsOn(save) ? ModernWords.Cased(text.Get("difficulty_hard")) : null }.OfType<string>());
    }

    /// <summary><paramref name="save"/>, with what is said beside how long it has been played.</summary>
    public static SavedGame Of(GameSession session, SaveData save, string beside)
    {
        int Has(string amount) => save.Amounts.GetValueOrDefault(amount);
        int Most(string amount) => save.Capacities.GetValueOrDefault(amount);
        WorldIndex world = session.WorldIndex;
        string? area = AreaOf(save, world);
        // The area by the name the map has it under, and one a mod adds by its own.
        string place = area is null ? session.Text.Get("menus_unknown_area") : session.Text.Find($"pause_area_{area}") ?? area.Replace('_', ' ');
        long minutes = save.PlayUpdates / 3600;
        string played = session.Text.Get("menus_played", ("hours", $"{minutes / 60}"), ("minutes", (minutes % 60).ToString("00", CultureInfo.InvariantCulture)));
        return new SavedGame(new ModernSave(
            area, CultureInfo.InvariantCulture.TextInfo.ToTitleCase(place.ToLowerInvariant()), KindOf(session.Text, save), beside, played, $"{Cinematics.Ending.CountItems(Most, save.Owned.Contains)}%",
            Has(Data.Amounts.Energy) % Hud.EnergyPerTank, Most(Data.Amounts.Energy) / Hud.EnergyPerTank, Has(Data.Amounts.Energy) / Hud.EnergyPerTank)) { Scene = CanBeTakenUp(save, world) ? LiveScene.Of(save) : null };
    }

    /// <summary>Whether the world has the place <paramref name="save"/> was saved at, and is still the one it was laid out for, as it may not be with a mod switched since.</summary>
    private static bool CanBeTakenUp(SaveData save, WorldIndex world) => world.HasEntry(save.Room, save.EntryPoint) && save.Layout?.Fits(world) != false;

    /// <summary>
    /// The area <paramref name="save"/> was saved in; null where the world has not its room, as one of a mod no longer
    /// played with: the game is listed all the same, to be copied or cleared.
    /// </summary>
    private static string? AreaOf(SaveData save, WorldIndex world) =>
        save.Layout?.Places.GetValueOrDefault(save.Room) is { } written ? RoomPlace.Read(written).Area
        : world.Rooms.Contains(save.Room) ? world.PlaceOf(save.Room).Area : null;

    /// <summary>The day of <paramref name="at"/>, as "Dec 3", in the order the language says it; its year said where it is not this one.</summary>
    private static string Day(GameText text, DateTime at) => text.Get("menus_day",
        ("month", text.Get("menus_months").Split(' ')[at.Month - 1]), ("day", $"{at.Day}")) + (at.Year == DateTime.Now.Year ? "" : $" {at.Year}");

    /// <summary>When <paramref name="at"/> was, as "Dec 3 12:30pm", or "3 déc. 12:30" in a language that counts the day's hours to 24.</summary>
    private static string When(GameText text, DateTime at) => $"{Day(text, at)} "
        + (text.Get("menus_clock") == "12" ? text.Get(at.Hour < 12 ? "menus_am" : "menus_pm", ("time", at.ToString("h:mm", CultureInfo.InvariantCulture))) : at.ToString("H:mm", CultureInfo.InvariantCulture));
}
