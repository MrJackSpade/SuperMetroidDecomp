using Engine.Ui;
using Engine.Actors;
using Engine.Content;
using Engine.Core;
using Game.Data;
using Godot;

namespace Game;

/// <summary>What the weapon readout reads from play each update.</summary>
/// <param name="Selected">What she has selected: an item, or "" for her beam.</param>
/// <param name="Ring">What Select steps through: "" for her beam, then each item she has, in the game's order.</param>
/// <param name="Ammo">For each item with a count she has, its count and how many she can carry.</param>
/// <param name="Fires">The weapon each item fires, for those that fire one.</param>
/// <param name="Firings">How many times a weapon has fired, and the last that did.</param>
/// <param name="Charge">How far her beam is charged, nought to one; below nought while it is not charging.</param>
/// <param name="InUse">Whether what she has selected is in use, as her grapple beam is while it is out and her X-ray scope while it is open.</param>
public readonly record struct ReadoutInput(
    string Selected, IReadOnlyList<string> Ring, IReadOnlyDictionary<string, (int Amount, int Capacity)> Ammo, IReadOnlyDictionary<string, string> Fires,
    (int Count, string Last) Firings, float Charge, bool InUse);
