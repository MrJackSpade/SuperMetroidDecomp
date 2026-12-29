using Engine.Ui;
using Godot;

namespace Game;

/// <summary>How the letters on the glass spark at one moment (<see cref="VisorBandGlass.SparksAt"/>).</summary>
/// <param name="Turn">Which turn of the letters' dots sparks: a new number for each; under nought for none.</param>
/// <param name="Glow">How much brighter a sparking dot is, swelling from nought and back within its turn.</param>
/// <param name="Flare">Which turn of letters flares: a new number for each; under nought for none.</param>
/// <param name="FlareGlow">How much brighter a letter flaring this turn is, fading.</param>
/// <param name="Fading">How much brighter a letter that flared the turn before still is.</param>
public readonly record struct Sparks(float Turn, float Glow, float Flare, float FlareGlow, float Fading);
