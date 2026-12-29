using Engine.Configuration;
using Engine.Core;
using Engine.Input;
using Game.Data;
using Game.Settings;
using Godot;
using Engine.Shared;

namespace Game.Schemes;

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
