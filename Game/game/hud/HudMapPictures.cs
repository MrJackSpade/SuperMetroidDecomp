using Engine.Configuration;
using Engine.Actors;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Looks;
using Engine.Ui;
using Engine.World;
using Game.Data;
using Game.Settings;
using Engine.Values;
using Godot;

namespace Game;

/// <summary>
/// What the HUD's map is drawn of, off the strip: its cells, of which the HUD shows <paramref name="Size"/> pixels, what lies under each of them, and the border about them, on black
/// of the border's size with an edge a pixel wide of <paramref name="Edge"/>, which lies at <paramref name="Border"/> from the
/// cells' corner.
/// </summary>
/// <param name="Cells">The map's cells, in no tree yet, hers in their middle.</param>
/// <param name="Size">How much of them the HUD shows, in pixels.</param>
/// <param name="Backing">What lies under each cell.</param>
/// <param name="BorderPicture">The edges of the map, its top and its right.</param>
/// <param name="Border">Where that picture lies, from the corner of the cells the HUD shows.</param>
/// <param name="Edge">The colour of the dark edge about it all.</param>
public sealed record HudMapPictures(MapView Cells, Vector2I Size, Texture2D Backing, Texture2D BorderPicture, Rect2I Border, Color Edge);
