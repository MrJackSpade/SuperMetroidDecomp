using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Input;
using Engine.Mods;
using Engine.Shared;
using Engine.Ui;
using Engine.World;
using Game.Compatibility;
using Game.Data;
using Godot;

namespace Game.Enemies;

/// <content>
/// What it does of itself each update, each stage of it a state of its own.
/// </content>
public partial class Torizo
{
    /// <summary>Has it do nothing of itself, its timeline alone moving it.</summary>
    protected virtual void StandIdle() => _stage.ChangeTo(new Idle());

    /// <summary>Nothing: its timeline alone moves it.</summary>
    private sealed class Idle : State<Torizo>
    {
        /// <inheritdoc/>
        public override State<Torizo> Step(Torizo torizo)
        {
            return torizo._stage.Current;
        }
    }

    /// <summary>It falls, or presses down where it rests.</summary>
    private sealed class Falling : State<Torizo>
    {
        /// <inheritdoc/>
        public override State<Torizo> Step(Torizo torizo)
        {
            torizo.MaybeDrool();
            torizo.ApplyGravity();
            return torizo._stage.Current;
        }
    }
}
