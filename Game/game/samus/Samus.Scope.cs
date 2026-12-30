using Engine.Configuration;
using System.Collections.ObjectModel;
using Engine.Actors;
using Engine.Collision;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Game.Data;
using Game.Settings;
using Godot;

namespace Game;

/// <content>
/// Taking up her X-ray scope: when it starts, what withholds it, and what it does to her movement while it holds time still.
/// </content>
public partial class Samus
{
    /// <summary>Whether something that has hold of her keeps her from her scope, as the giant Metroid does while it drains her.</summary>
    public virtual bool ScopeWithheld { get; set; }

    /// <summary>
    /// Whether she was standing, running, crouching, stopped by a wall or looking through the scope as her last update
    /// ended, and as the one before it ended: the scope starts only from two such updates together. The scope counts
    /// as she stands or crouches in it, as the cartridge's poses for it are kinds of standing and crouching, so a scope
    /// closed may be taken up again on the update it lets go.
    /// </summary>
    private bool _atRestForScope, _atRestForScopeBefore;

    /// <summary>
    /// Whether the X-ray scope starts on this update, asked of a Samus who stands, runs, crouches or is stopped by a
    /// wall: she is told to look through it (<see cref="Actions.UseXray"/>); time is not held still, as the cartridge's run handler
    /// takes the scope up only while it runs; she was so on her update before as well; she is not settling from a
    /// landing, nor moving up or down; her grapple beam is put away; nothing that has hold of her withholds it; and no
    /// power bomb's blast is under way.
    /// </summary>
    /// <param name="input">What she is told on this update.</param>
    /// <returns>Whether it does.</returns>
    protected virtual bool ScopeStarts(GameInput input) =>
        input.IsHeld(Actions.UseXray) && !Stops.HasFlag(Engine.World.Stopped.Enemies)
        && _atRestForScopeBefore && !ScopeWithheld
        && State is not StandingState { IsSettling: true }
        && Velocity.Y.IsZero
        && Grapple is not { IsOut: true }
        && !PowerBombBlasts.UnderWayIn(Room);

    /// <summary>
    /// The scope taken up: she looks through it, unless its beam is still open from before, left on its course or
    /// stranded beneath her own control, when taking it up only finishes that beam, as the cartridge's second setup
    /// under direct G-Mode does, and she goes on as she is.
    /// </summary>
    /// <returns>The state she looks through it in; null where she goes on as she is.</returns>
    protected virtual XrayState? TakeUpScope()
    {
        if (Xray is { IsOpen: true } beam)
        {
            beam.Finish(this);
            return null;
        }

        // Taken up on the last update of a throw, whose end outranks what her input asks, the scope's pose is not
        // taken: she stays in her own pose and control, and the scope opens holding time still about her, as the
        // cartridge's knockback's end outranks the scope's command on that update (X-Mode).
        if (Thrown is { UpdatesLeft: 1 } && Xray is { } scope)
        {
            scope.Open(this, holdsTime: true);
            return null;
        }

        return XrayState.Of(this);
    }

    /// <summary>
    /// Whether her own movement is held still: while her X-ray scope holds time still about her own control
    /// (<see cref="SamusXray.HoldsTime"/>), as the cartridge's frozen time skips her ordinary movement and runs her
    /// poses. A shinespark, its windup among it, moves all the same, and so does the scope's own state: each has a
    /// movement of its own on the cartridge, which frozen time does not skip.
    /// </summary>
    protected internal override bool HoldsOwnMovement => Xray is { HoldsTime: true } && State is not (ShinesparkState or XrayState);

    /// <summary>
    /// Stands her up as the scope ends that held time still about her own control: a crouched body is left for the
    /// crouch, in the scope's state or out of it, and anything else for standing, at once, as the cartridge's end of
    /// the scope puts her pose and her movement at rest whatever she was doing (the stand-up glitch), and leaves her
    /// speeds as they are. She takes the form outright, her feet where they were and no room felt for it, as the
    /// cartridge's end of the scope lifts her middle by as much as the new pose is taller.
    /// </summary>
    public virtual void StandUpAsTheScopeEnds()
    {
        bool crouched = Form == Crouching;
        TakeFormOutright(crouched ? Crouching : Standing, feetKept: true, atOnce: true);
        ChangeState(crouched ? CrouchingState.Of(this) : StandingState.Of(this));
    }
}
