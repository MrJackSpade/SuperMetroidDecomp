using Engine.Content;
using Godot;

namespace Game.Rooms;

/// <summary>What is wrong with the settings a room's file gives a thing that lays others: <see cref="RoomLaying"/> tells of it with the file.</summary>
/// <param name="what">What is wrong, read on after the thing's name, as "does not name its way out".</param>
public sealed class LayingException(string what) : Exception(what);
