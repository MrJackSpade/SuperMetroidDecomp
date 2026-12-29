using Engine.Configuration;
using Engine.Core;
using Engine.Input;
using Engine.Ui;
using Game.Settings;
using Godot;

namespace Game.Menus;

/// <summary>What is said of a saved game: the area it was saved in, null where the world has not the room, where it was saved, what kind of game it is where it is not the game as it is, when it was saved, how long it has been played, how much has been found, its energy, and how many tanks there are and how many full.</summary>
internal sealed record ModernSave(
    string? Area, string Place, string Kind, string When, string Played, string Items, int Energy, int Tanks, int Full);
