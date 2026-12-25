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

/// <summary>
/// MODERN on a touch screen: a stick on the left, and SHOT and JUMP on the right; the rest of play is the HUD's own controls
/// (#4627). The stick has three zones by how far it is pulled, each a share of its reach: the inner turns Samus to face the
/// way pulled and aims, without moving her (straight up aims up, straight down crouches, a diagonal aims diagonally that
/// way); the middle moves her, as the d-pad held that way does; the outer moves her and runs. SHOT uses whatever is
/// armed, the X-ray scope among it (#4858).
/// </summary>
public sealed class ModernTouchScheme : TouchScheme
{
    /// <summary>The names of its three inputs, which are its controls' names too.</summary>
    private const string StickInput = "stick", ShotInput = "shot", JumpInput = "jump";

    /// <summary>
    /// How near its middle the stick holds nothing, how far the inner zone reaches (a fifth wider, twice over, for aiming
    /// without moving: #4847, #4852) and how far the middle zone, as shares of the stick's reach.
    /// </summary>
    private const float Still = 3 / 44f, Inner = 19 / 44f, Middle = 28 / 44f;

    /// <summary>What the stick asks for, each pressed on the first update it does.</summary>
    private readonly HeldIntents _pulled = new();

    /// <inheritdoc/>
    public override string Name => ModernScheme.Called;

    /// <inheritdoc/>
    public override IReadOnlyList<SchemeInput> Inputs { get; } = [new(StickInput, "", []), new(ShotInput, "touch_shot", []), new(JumpInput, "touch_jump", [])];

    /// <inheritdoc/>
    /// <remarks>SHOT and JUMP are half as large again as they first were (#4851).</remarks>
    public override IReadOnlyList<TouchPlace> Screen { get; } =
    [
        new(StickInput, "", TouchShape.Stick, ScreenCorner.BottomLeft, new Vector2(52, 52), 88, [Inner, Middle]),
        new(ShotInput, "touch_shot", TouchShape.Round, ScreenCorner.BottomRight, new Vector2(100, 30), 54),
        new(JumpInput, "touch_jump", TouchShape.Round, ScreenCorner.BottomRight, new Vector2(34, 52), 66),
    ];

    /// <inheritdoc/>
    public override void Step(SchemeInputs inputs, SchemeSituation situation, SchemeIntents intents)
    {
        ArgumentNullException.ThrowIfNull(inputs);
        ArgumentNullException.ThrowIfNull(intents);
        InputState stick = inputs[StickInput], jump = inputs[JumpInput];
        _pulled.Give(intents, WantedBy(new Vector2(stick.X, stick.Y)));
        intents.Give(Actions.UseInHand, inputs[ShotInput]);
        TouchJump.Give(jump, situation, intents);
    }

    /// <summary>What the stick pulled by <paramref name="pull"/>, a share of its reach each way, wants.</summary>
    /// <param name="pull">How far it is pulled, from -1 to 1 each way, right and down being more.</param>
    /// <returns>The intents held; none while it is as good as let go.</returns>
    public static IEnumerable<GameAction> WantedBy(Vector2 pull)
    {
        float far = pull.Length();
        if (far < Still)
            return [];
        int way = TouchWays.Of(pull);
        if (far >= Inner)
            return far < Middle ? TouchWays.Directions(way) : [.. TouchWays.Directions(way), Actions.Run];

        // The inner zone: turned to face the way, aiming as it points, never moved.
        return way switch
        {
            0 => [GameAction.FaceRight],
            1 => [GameAction.FaceRight, Actions.AngleUp],
            2 => [GameAction.Up],
            3 => [GameAction.FaceLeft, Actions.AngleUp],
            4 => [GameAction.FaceLeft],
            5 => [GameAction.FaceLeft, Actions.AngleDown],
            6 => [GameAction.Down],
            _ => [GameAction.FaceRight, Actions.AngleDown],
        };
    }
}

/// <summary>
/// The jump of a touch screen: a jump, and toward a wall within reach that she spins at, a jump off it, turned from it, with no
/// press of the way away first (#4853), which is too hard on a touch screen. Not while play is held to the cartridge's.
/// </summary>
internal static class TouchJump
{
    /// <summary>Answers what a touch scheme's jump asks for.</summary>
    /// <param name="jump">What the jump's control is doing.</param>
    /// <param name="situation">Samus as she stands.</param>
    /// <param name="intents">What the player wants, which it is written into.</param>
    public static void Give(InputState jump, SchemeSituation situation, SchemeIntents intents)
    {
        intents.Give(GameAction.Jump, jump);
        if (SamusSituation.Of(situation) is { SpinsTowardWall: true, HeldToCartridge: false })
            intents.Give(Actions.WallJump, jump);
    }
}
