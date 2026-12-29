using Engine.Configuration;
using Engine.Core;
using Engine.Input;
using Game.Data;
using Game.Settings;
using Godot;
using Engine.Shared;

namespace Game.Schemes;

/// <summary>
/// CLASSIC on a touch screen: the cartridge's controller laid over play, its d-pad, A, B, X, Y, L, R, SELECT and START. Each
/// button gives what the player mapped it to, or what they have on that control of the cartridge's
/// (<see cref="PlayerSettings.TouchActionOf"/>); A confirms and B goes back as well, as the cartridge's menus read them.
/// </summary>
/// <param name="classic">The scheme for the buttons, whose answer to the same inputs it gives.</param>
public sealed class ClassicTouchScheme(ClassicScheme classic) : TouchScheme
{
    /// <summary>The d-pad's name, and START's, which are not mapped.</summary>
    public const string Pad = "pad", Start = "start";

    /// <summary>The inputs A, B and START give the menus: confirming, going back, and the pause.</summary>
    private static readonly IReadOnlyList<SchemeInput> Menus = [.. new[] { GameAction.Confirm, GameAction.Cancel, GameAction.Pause }.Select(action => new SchemeInput(action.Name, action.Name, []))];

    /// <inheritdoc/>
    public override string Name => ClassicScheme.Called;

    /// <inheritdoc/>
    public override bool IsMapped => true;

    /// <inheritdoc/>
    public override IReadOnlyList<SchemeInput> Inputs { get; } = [.. ClassicScheme.AllInputs, .. Menus];

    /// <inheritdoc/>
    /// <remarks>The d-pad and the four buttons stand as the cartridge's do, its shoulders below the strip, and SELECT and START between.</remarks>
    public override IReadOnlyList<TouchPlace> Screen { get; } =
    [
        new(Pad, "", TouchShape.Pad, ScreenCorner.BottomLeft, new Vector2(42, 42), 68),
        new(Controls.A, WordsOf(Controls.A), TouchShape.Round, ScreenCorner.BottomRight, new Vector2(22, 48), 26),
        new(Controls.B, WordsOf(Controls.B), TouchShape.Round, ScreenCorner.BottomRight, new Vector2(48, 22), 26),
        new(Controls.X, WordsOf(Controls.X), TouchShape.Round, ScreenCorner.BottomRight, new Vector2(48, 74), 26),
        new(Controls.Y, WordsOf(Controls.Y), TouchShape.Round, ScreenCorner.BottomRight, new Vector2(74, 48), 26),
        new(Controls.L, WordsOf(Controls.L), TouchShape.Long, ScreenCorner.TopLeft, new Vector2(36, 17), 40),
        new(Controls.R, WordsOf(Controls.R), TouchShape.Long, ScreenCorner.TopRight, new Vector2(36, 17), 40),
        new(Controls.Select, WordsOf(Controls.Select), TouchShape.Long, ScreenCorner.BottomMiddle, new Vector2(-30, 17), 40),
        new(Start, WordsOf(Start), TouchShape.Long, ScreenCorner.BottomMiddle, new Vector2(30, 17), 40),
    ];

    /// <summary>The name of the words the button for the cartridge's control <paramref name="control"/> is shown by, as the Touch Mapping page names it too.</summary>
    /// <param name="control">One of the cartridge's controls, or <see cref="Start"/>.</param>
    public static string WordsOf(string control) => "touch_" + control;

    /// <inheritdoc/>
    public override IEnumerable<string> InputsOf(GameSession session, string control)
    {
        ArgumentNullException.ThrowIfNull(session);
        if (control == Start)
            return [GameAction.Pause.Name];
        if (!Controls.All.Contains(control))
            return [control];
        string? menus = control == Controls.A ? GameAction.Confirm.Name : control == Controls.B ? GameAction.Cancel.Name : null;
        return new[] { new PlayerSettings(session.Configuration).TouchActionOf(session.Options, control), menus }.OfType<string>();
    }

    /// <inheritdoc/>
    public override void Step(SchemeInputs inputs, SchemeSituation situation, SchemeIntents intents)
    {
        ArgumentNullException.ThrowIfNull(inputs);
        classic.Answer(inputs, situation, intents);
        PlayInputs.Pass(Menus, inputs, intents);
        TouchJump.Give(inputs[GameAction.Jump.Name], situation, intents);
    }
}
