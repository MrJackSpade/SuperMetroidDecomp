using Godot;
using System.Linq;

namespace Game.Menus;

/// <summary>A moment of one of the lit opening's scenes (<see cref="TitleCloseUps"/>).</summary>
/// <param name="PerPixel">How much of the floor there is to a pixel of the screen.</param>
/// <param name="Middle">The point of the floor at the middle of the standard screen, in the floor's own points.</param>
/// <param name="Look">How the lab is lit.</param>
public readonly record struct TitleCloseUp(double PerPixel, Vector2 Middle, TitleEntranceLook Look);
