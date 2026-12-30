using System.Diagnostics.CodeAnalysis;
using Engine.Configuration;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Ui;
using Game.Assists;
using Game.Data;
using Engine.Filters;
using Game.Schemes;
using Game.Settings;

namespace Game.Menus;

/// <content>
/// The controls' rows: the scheme played with, a controller's face labels, and making a layout for one.
/// </content>
public partial class OptionsMenuMode
{
    /// <summary>The row of the control style, Samus's scheme of keys and controllers: under TAS SYNC the cartridge's, CLASSIC, whatever is set (#4825).</summary>
    private OptionsRow StyleRow() => SchemeRow("menu_style", SchemeFor.Physical, () => Session.Schemes.Play.Name) with
    {
        Locked = HeldToCartridge, HeldWhy = Make.WordsIfHad("menu_held_tas_sync"), About = Make.About("menu_style"),
        Differs = () => ControlStyle != ClassicScheme.Called,
        Restores = () => ControlStyle = ClassicScheme.Called,
    };

    /// <summary>The row, named by the words named <paramref name="name"/>, that steps through the control schemes for <paramref name="what"/>, showing the one played with, whose name is <paramref name="played"/>.</summary>
    /// <param name="name">What the game's text has the row's words under.</param>
    /// <param name="what">Whether they are the schemes of keys and controllers, or of the touch screen.</param>
    /// <param name="played">Asked for the scheme's name each time the row is shown.</param>
    private OptionsRow SchemeRow(string name, SchemeFor what, Func<string> played) =>
        new(Words(name), () => _schemes.For(Session, what).First(scheme => scheme.Name == played()).Words.ToUpperInvariant(),
            by => _schemes.Step(Session, what, by));

    /// <summary>
    /// The row of what the face buttons of the kind of controller held are labelled, kept as it is stepped: the one held
    /// as it is shown or stepped, or <paramref name="controller"/>, held as the page was made, once none is.
    /// </summary>
    /// <param name="controller">Godot's number for that controller.</param>
    private OptionsRow FaceLabelsRow(int controller)
    {
        int Now() => Controllers.Held ?? controller;
        string Id() => ControllerInput.IdOf(Now());
        return new(Words("menu_face_buttons"), () => Words($"menu_face_buttons_{Session.Options.ChosenLabels(Id()).ToString().ToLowerInvariant()}"), by =>
        {
            Session.Options.Label(Id(), FaceButtons.Step(Session.Options.ChosenLabels(Id()), by));
            Session.Options.Save();
        }, Glyphs: () => FaceButtons.GlyphsOf(ControllerInput.LabelsOf(Session.Options, Now())));
    }

    /// <summary>Begins making a layout for a controller, the Advanced page saying what it asks for.</summary>
    private void BeginSetup()
    {
        // With no controller to ask there is nothing to lay out, and the page stays as it is.
        var setup = new ControllerSetup(Session.Options);
        _setup = setup.IsDone ? null : setup;
        Book.Show(Book.Page, Book.Row);
    }
}
