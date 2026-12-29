using System.IO.Compression;
using System.Threading;
using System.Threading.Tasks;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Ui;
using Game.MusicPacks;
using Game.Settings;
using Game.Sprites;
using Godot;

namespace Game.Menus;

/// <summary>The letters of words not the game's own.</summary>
internal static class ModWords
{
    /// <summary><paramref name="words"/> in capitals where <paramref name="capitals"/>, else as they are written.</summary>
    public static string Capitals(this string words, bool capitals) => capitals ? words.ToUpperInvariant() : words;
}
