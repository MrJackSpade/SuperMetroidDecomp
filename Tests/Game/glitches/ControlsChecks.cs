using Engine.Configuration;
using Engine.Actors;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Engine.Ui;
using Game.Data;
using Game.Menus;
using Game.Schemes;
using Game.Settings;

namespace Game.Tests.Glitches;

/// <summary>
/// The Controls page: AUTO RUN (#4290), the control STYLE's item buttons (#4295) and the button mapping (#4294). Each is
/// set aside under TAS SYNC.
/// </summary>
public sealed class ControlsChecks
{
    /// <summary>A flat room to stand in.</summary>
    private static GlitchRoom Floor() => GlitchRoom.Open("controls_floor", 32, 16, (_, row) => row >= 14);

    /// <summary>A play on the floor with TAS SYNC off, Samus with Missiles and Super Missiles, and the style <paramref name="style"/>.</summary>
    /// <param name="room">The room she stands in, its floor along block row 14.</param>
    /// <param name="style">The control style, by the name the setting keeps.</param>
    private static GlitchPlay Standing(GlitchRoom room, string style)
    {
        var play = new GlitchPlay(room, PixelPosition.FromWhole(256, 176), Facing.Right);
        new PlayerChoices(play.Session.Configuration).TasSync = false;
        new PlayerChoices(play.Session.Configuration).ControlStyle = style;
        foreach (string amount in new[] { Amounts.Missiles, Amounts.SuperMissiles })
        {
            play.Samus.Inventory.SetCapacity(amount, 10);
            play.Samus.Inventory.Fill(amount);
        }

        play.Step();
        return play;
    }

    /// <summary>The run is held for her from the update after AUTO RUN is turned on, and no more once TAS SYNC is on, though AUTO RUN still is.</summary>
    [Check]
    public void AutoRunHoldsTheRunButNotUnderTasSync()
    {
        GlitchRoom room = Floor();
        using GlitchPlay play = Standing(room, "CLASSIC");
        Expect.False(play.Samus.DashIsHeld, "with AUTO RUN off nothing holds the run");

        // The scheme commands the run from the setting as the next update begins (#5254).
        new PlayerChoices(play.Session.Configuration).AutoRun = true;
        play.StepInputs("right");
        Expect.True(play.Samus.DashIsHeld, "with AUTO RUN on the run is held for her");
        play.StepInputs("down", "angle_up", "angle_down", "attack");
        Expect.True(!play.Samus.DashIsHeld && play.Samus.Input.IsHeld(Actions.CrystalFlash), "and at rest it is not, and a crystal flash's buttons ask for one");
        new PlayerChoices(play.Session.Configuration).TasSync = true;
        play.StepInputs("right");
        Expect.False(play.Samus.DashIsHeld, "under TAS SYNC AUTO RUN is set aside");
    }

    /// <summary>With AUTO RUN on, the X-ray scope chosen as she runs, or in her hand as she sets off, opens at the run button alone (#5682).</summary>
    [Check]
    public void AutoRunDoesNotOpenTheXrayScope()
    {
        GlitchRoom room = Floor();
        using GlitchPlay play = Standing(room, "CLASSIC");
        new PlayerChoices(play.Session.Configuration).AutoRun = true;
        play.Samus.Inventory.Grant(Equipment.XrayScope);
        play.Steps(60);
        for (int update = 0; update < 20; update++)
            play.StepInputs("right");
        for (int presses = 0; play.Samus.Armed() != Equipment.XrayScope; presses++)
        {
            Expect.True(presses < 5, $"item select comes to the scope, and is at \"{play.Samus.Armed()}\"");
            play.StepInputs("right", "item_select");
            Expect.True(play.Samus.State is RunningState, $"she runs on as she chooses, and is not in {play.Samus.State.GetType().Name}");
            play.StepInputs("right");
        }

        for (int update = 0; update < 20; update++)
        {
            play.StepInputs("right");
            Expect.True(play.Samus.State is RunningState, $"with the scope in hand she goes on, and is not in {play.Samus.State.GetType().Name}");
        }

        for (int update = 0; update < 5; update++)
            play.StepInputs("run");
        Expect.True(play.Samus.State is XrayState, $"the run button opens it, and she is in {play.Samus.State.GetType().Name}");
    }

    /// <summary>With the CUSTOM style an item's own button chooses it, in place of any other chosen, and puts it away when it is chosen already; that of an item she has none of does nothing.</summary>
    [Check]
    public void CustomSelectButtonsToggleTheirItem()
    {
        GlitchRoom room = Floor();
        using GlitchPlay play = Standing(room, "CUSTOM");
        play.StepInputs(Actions.ChooseMissile.Name);
        Expect.Equal(Amounts.Missiles, play.Samus.Armed(), "the Missile's button selects Missiles");
        play.StepInputs();
        play.StepInputs(Actions.ChooseSuperMissile.Name);
        Expect.Equal(Amounts.SuperMissiles, play.Samus.Armed(), "the Super Missile's button selects Super Missiles");
        play.StepInputs();
        play.StepInputs(Actions.ChooseSuperMissile.Name);
        Expect.Equal("", play.Samus.Armed(), "pressed again it puts the beam back");
        play.StepInputs();
        play.StepInputs(Actions.ChoosePowerBomb.Name);
        Expect.Equal("", play.Samus.Armed(), "the button of an item she has not does nothing");
    }

    /// <summary>
    /// With the MODERN style an item's button has it in hand and fires it once while held, and the X-ray's looks through the scope;
    /// item select and cancel do nothing and are none of its inputs; and under TAS SYNC an item's button does nothing.
    /// </summary>
    [Check]
    public void ModernItemButtonsUseTheirItemAtOnce()
    {
        GlitchRoom room = Floor();
        using GlitchPlay play = Standing(room, "MODERN");
        int before = play.Samus.Inventory.Amount(Amounts.Missiles);
        play.StepInputs(PlayInputs.Missile);
        Expect.Equal(Amounts.Missiles, play.Samus.Armed(), "the Missile's button puts Missiles in hand");
        for (int update = 0; update < 4; update++)
            play.StepInputs(PlayInputs.Missile);
        Expect.Equal(before - 1, play.Samus.Inventory.Amount(Amounts.Missiles), "and fires one at once");
        play.StepInputs();
        Expect.Equal("", play.Samus.Armed(), "let go, the beam is back in hand");
        play.Samus.Inventory.Grant(Equipment.XrayScope);
        play.StepInputs(PlayInputs.Xray);
        Expect.True(play.Samus.Input.IsHeld(Actions.UseXray) && !play.Samus.Input.IsHeld(Actions.Run), "the X-ray's button uses the scope, and runs nothing");
        play.StepInputs();

        // Nothing to cycle through: item select and item cancel do nothing, and have no rows (#4455, #4456).
        string[] cycling = [Actions.ItemSelect.Name, Actions.ItemCancel.Name];
        play.StepInputs(cycling);
        Expect.Equal("", play.Samus.Armed(), "item select chooses nothing");
        Expect.False(cycling.Any(name => ModernScheme.AllInputs.Any(input => input.Name == name)), "the Modern's Mapping page lists item select or cancel");
        Expect.True(cycling.All(name => ClassicScheme.AllInputs.Any(input => input.Name == name)), "the Classic's lists both");

        new PlayerChoices(play.Session.Configuration).TasSync = true;
        play.StepInputs(PlayInputs.Missile);
        Expect.False(play.Samus.IsShotHeld(play.Samus.Input), "under TAS SYNC an item button fires nothing");
        Expect.Equal("", play.Samus.Armed(), "under TAS SYNC an item button selects nothing");
    }

    /// <summary>The mapping names a face button kept by its number as nothing, one kept by where it lies by its letter, any other by its number, and a key as it always did.</summary>
    [Check]
    public void AFaceButtonBoundBeforeIsNamedNothingUntilItIsBoundAgain()
    {
        GameText text = GameText.Of("the mapping's words", new Dictionary<string, string> { ["mapping_none"] = "NONE", ["mapping_pad"] = "PAD {number}", ["mapping_axis"] = "AXIS {number}" });
        var options = new Options();
        options.Bindings[GameAction.Jump.Name] = ["key:X", "pad:1"];
        Expect.Equal("", ButtonMapping.NameOf(options, text, options.ButtonsOf(GameAction.Jump.Name), onController: true), "a face button bound before is blank");
        Expect.Equal("X", ButtonMapping.NameOf(options, text, options.ButtonsOf(GameAction.Jump.Name), onController: false), "its key is named as ever");
        options.Bindings[GameAction.Jump.Name] = ["key:X", "face:0"];
        Expect.Equal("A", ButtonMapping.NameOf(options, text, options.ButtonsOf(GameAction.Jump.Name), onController: true), "bound where it lies, it is named by its letter");
        options.Bindings[GameAction.Jump.Name] = ["key:X", "pad:9"];
        Expect.Equal("PAD 9", ButtonMapping.NameOf(options, text, options.ButtonsOf(GameAction.Jump.Name), onController: true), "any other button is named by its number");
    }

    /// <summary>The Grapple Beam's message draws one button where its input is on a shoulder button, and none where it is on a face button kept by its number.</summary>
    [Check]
    public void AnItemsMessageDrawsNothingForAFaceButtonBoundBefore()
    {
        GlitchRoom room = Floor();
        using GlitchPlay play = Standing(room, "MODERN");
        GameSession session = play.Session;
        MessageLettering lettering = MessageBoxStyle.Read(session.Content, session.Definition.MessageBoxFile).Lettering;

        Dictionary<string, List<string>> bound = session.Schemes.Mapping.Kept(session.Schemes.Play);
        bound[PlayInputs.Grapple] = ["pad:9"];
        Expect.Equal(1, ButtonsDrawn(), "the grapple's button is drawn by its name");
        bound[PlayInputs.Grapple] = ["pad:1"];
        Expect.Equal(0, ButtonsDrawn(), "a face button bound before is drawn as nothing (#5046)");

        int ButtonsDrawn()
        {
            WrittenMessage written = ItemMessages.Write(session, "grapple_beam", lettering)
                ?? throw new InvalidOperationException("The grapple beam has no written message.");
            int drawn = written.Lines.Sum(line => line.Count(piece => piece.Drawn is not null));
            lettering.Lay(written, session.Content).Free();
            return drawn;
        }
    }

    /// <summary>
    /// The Morph Ball's message names the way to press as a word in the cartridge's box, as the cartridge writes it, and
    /// draws it as an arrow on the visor.
    /// </summary>
    [Check]
    public void TheMorphBallsDirectionIsAWordInTheBoxAndAnArrowOnTheVisor()
    {
        GlitchRoom room = Floor();
        using GlitchPlay play = Standing(room, "CLASSIC");
        GameSession session = play.Session;
        MessageLettering lettering = MessageBoxStyle.Read(session.Content, session.Definition.MessageBoxFile).Lettering;
        WrittenMessage written = ItemMessages.Write(session, "morph_ball", lettering) ?? throw new InvalidOperationException("The Morph Ball has no written message.");
        Expect.Equal("PRESS DOWN TWICE TO ROLL UP.", string.Concat(written.Lines[^1].Select(piece => piece.Words)), "in the cartridge's box");
        Expect.True(written.Lines[^1].All(piece => piece.Picture.Length == 0 && piece.Drawn is null), "in the box no arrow is drawn");
        lettering.Lay(written, session.Content).Free();

        BandMessage onVisor = ItemMessages.ForBand(session, "morph_ball", lettering, VisorBand.DataOf(session.Content))
            ?? throw new InvalidOperationException("The Morph Ball has no message on the visor.");
        Expect.Equal("PRESS  TWICE TO ROLL UP.", string.Concat(onVisor.Use[^1].Select(piece => piece.Words)), "on the visor");
        Godot.Control arrow = onVisor.Use[^1].Single(piece => piece.Drawn is not null).Drawn!;
        Expect.True(arrow is Godot.TextureRect, "on the visor the way is its arrow");
        arrow.Free();
    }

    /// <summary>On a controller labelled as a PlayStation's, the reserve tank's message draws the cross, though an old options file has confirming on a button's number.</summary>
    [Check]
    public void TheReserveTanksMessageDrawsTheButtonTheMenusConfirmOn()
    {
        GlitchRoom room = Floor();
        using GlitchPlay play = Standing(room, "CLASSIC");
        GameSession session = play.Session;
        MessageLettering lettering = MessageBoxStyle.Read(session.Content, session.Definition.MessageBoxFile).Lettering;

        // As an options file from before #4896 has it, whose player never chose it (#5046).
        session.Options.Bindings[GameAction.Confirm.Name] = ["key:X", "pad:0"];
        session.Options.Label(ControllerInput.IdOf(0), FaceLabels.PlayStation);
        int? played = Controllers.Played;
        Controllers.Played = 0;
        try
        {
            WrittenMessage written = ItemMessages.Write(session, "reserve_tank", lettering)
                ?? throw new InvalidOperationException("The reserve tank has no written message.");
            Expect.True(written.Lines.Any(line => line.Any(piece => piece.Drawn is ButtonPicture button && button.Picture == lettering.GlyphOf("cross"))),
                "the message draws the cross, which the menus confirm on");
            lettering.Lay(written, session.Content).Free();
        }
        finally
        {
            Controllers.Played = played;
        }
    }

    /// <summary>
    /// On the mapping's page two of the cartridge's controls change places, a direction takes a button from whatever had
    /// it, Start's is taken by none, a direction takes the stick while the menus keep their own buttons, and resetting puts
    /// all of it back.
    /// </summary>
    [Check]
    public void MappingBindsSwapsAndResets()
    {
        GlitchRoom room = Floor();
        using GlitchPlay play = Standing(room, "CLASSIC");
        Options options = play.Session.Options;
        var mapping = new CartridgeMapping(play.Session, () => play.Session.Schemes.Play, keepsMenuDirections: false);
        try
        {
            // A button of another of the cartridge's controls swaps the two actions, as on the cartridge's page.
            string jumpControl = CartridgeControls.ControlOf(options, GameAction.Jump.Name), shotControl = CartridgeControls.ControlOf(options, GameAction.Attack.Name);
            Expect.True(mapping.Bind(GameAction.Attack.Name, options.Bindings[jumpControl][0]), "the shot takes the jump's button");
            Expect.Equal(jumpControl, CartridgeControls.ControlOf(options, GameAction.Attack.Name), "the shot is on the jump's control");
            Expect.Equal(shotControl, CartridgeControls.ControlOf(options, GameAction.Jump.Name), "and the jump on the one the shot left");

            // Start keeps its button.
            Expect.False(mapping.Bind(GameAction.Jump.Name, options.ButtonsOf(GameAction.Pause.Name)[0]), "no row takes Start's button");

            // A D-pad button given to the jump leaves the player's direction and stays the menus' (#4747); the
            // cartridge's own page gives no row a button of the menus' directions.
            Expect.True(mapping.Bind(GameAction.Jump.Name, "pad:11"), "the jump takes the D-pad's up");
            Expect.False(options.ButtonsOf(GameAction.Up.Name).Contains("pad:11"), "the player's up gives it up");
            Expect.True(options.ButtonsOf(GameAction.MenuUp.Name).Contains("pad:11"), "the menus' up keeps it");
            Expect.False(new CartridgeMapping(play.Session, () => play.Session.Service<SamusSchemes>().Classic(play.Session), keepsMenuDirections: true).Bind(GameAction.Jump.Name, "pad:12"), "the cartridge's page takes no button of the menus' directions");

            // A direction takes the stick alone, and the menus' direction has the stick as well as its own buttons.
            Expect.True(mapping.Bind(GameAction.Left.Name, "axis:0-"), "the player's left takes the stick");
            Expect.True(options.ButtonsOf(GameAction.Left.Name).SequenceEqual(["axis:0-"]), "the player's left is the stick's alone");
            Expect.True(options.ButtonsOf(GameAction.MenuLeft.Name).SequenceEqual(["key:Left", "pad:13", "axis:0-"]), "the menus' left has its own and the stick");

            // A direction takes a button of the cartridge's controls, which the control gives up (#4457).
            string taken = options.Bindings[jumpControl][0];
            Expect.True(mapping.Bind(GameAction.Right.Name, taken), "a direction takes a button of the cartridge's controls");
            Expect.True(options.ButtonsOf(GameAction.Right.Name).SequenceEqual([taken]), "the direction has it");
            Expect.False(options.Bindings[jumpControl].Contains(taken), "and the control it was on gives it up");
            Expect.True(mapping.Bind(GameAction.Right.Name, "key:Q"), "a direction takes a free button");
            Expect.Equal("Q", mapping.ButtonOf(GameAction.Right.Name), "and shows it");
            Expect.True(mapping.Bind(GameAction.Down.Name, "key:Q"), "another direction takes it from the first");
            Expect.Equal("NONE", mapping.ButtonOf(GameAction.Right.Name), "which is left with none");

            mapping.Reset();
            Expect.Equal(Actions.StandardControls[GameAction.Attack.Name], CartridgeControls.ControlOf(options, GameAction.Attack.Name), "reset puts the shot back");
            Expect.True(options.ButtonsOf(GameAction.Left.Name).SequenceEqual(Options.StandardBindings[GameAction.Left.Name]), "and the directions back to all of theirs");
        }
        finally
        {
            mapping.Reset();
        }
    }
}
