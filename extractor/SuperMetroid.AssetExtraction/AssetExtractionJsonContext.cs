using System.Text.Json.Serialization;

namespace SuperMetroid.AssetExtraction;

/// <summary>
/// The source-generated JSON metadata of every type SuperMetroid.AssetExtraction's documents and reports serialize (#2602), and of
/// every type they reach, each under its own name; <see cref="AssetExtractionJson"/> binds a call's options to it.
/// </summary>
[JsonSerializable(typeof(global::SuperMetroid.AssetExtraction.Artwork.ConvertedSheetDocument), TypeInfoPropertyName = "SuperMetroid_AssetExtraction_Artwork_ConvertedSheetDocument")]
[JsonSerializable(typeof(global::SuperMetroid.AssetExtraction.Artwork.ConvertedSheetFrameDocument), TypeInfoPropertyName = "SuperMetroid_AssetExtraction_Artwork_ConvertedSheetFrameDocument")]
[JsonSerializable(typeof(global::SuperMetroid.AssetExtraction.Artwork.PaletteRgb5), TypeInfoPropertyName = "SuperMetroid_AssetExtraction_Artwork_PaletteRgb5")]
[JsonSerializable(typeof(global::SuperMetroid.AssetExtraction.Artwork.PaletteRgb5[]), TypeInfoPropertyName = "SuperMetroid_AssetExtraction_Artwork_PaletteRgb5A")]
[JsonSerializable(typeof(global::SuperMetroid.AssetExtraction.Artwork.PaletteRgb5[][]), TypeInfoPropertyName = "SuperMetroid_AssetExtraction_Artwork_PaletteRgb5A_A")]
[JsonSerializable(typeof(global::SuperMetroid.AssetExtraction.Enemies.EnemyVariantDocument), TypeInfoPropertyName = "SuperMetroid_AssetExtraction_Enemies_EnemyVariantDocument")]
[JsonSerializable(typeof(global::SuperMetroid.AssetExtraction.Enemies.SpawnedObjectSheetDocument), TypeInfoPropertyName = "SuperMetroid_AssetExtraction_Enemies_SpawnedObjectSheetDocument")]
[JsonSerializable(typeof(global::SuperMetroid.Core.Audio.MusicTrack), TypeInfoPropertyName = "SuperMetroid_Core_Audio_MusicTrack")]
[JsonSerializable(typeof(global::SuperMetroid.Core.Samus.Drawing.SamusArmCannonDrawOrder), TypeInfoPropertyName = "SuperMetroid_Core_Samus_Drawing_SamusArmCannonDrawOrder")]
[JsonSerializable(typeof(global::SuperMetroid.Core.Samus.Poses.SamusPoseId), TypeInfoPropertyName = "SuperMetroid_Core_Samus_Poses_SamusPoseId")]
[JsonSerializable(typeof(global::SuperMetroid.Core.Samus.Projectiles.SamusProjectileDirection), TypeInfoPropertyName = "SuperMetroid_Core_Samus_Projectiles_SamusProjectileDirection")]
[JsonSerializable(typeof(global::SuperMetroid.Core.Spatial.Extent16<global::SuperMetroid.Core.Spatial.ImagePixels>), TypeInfoPropertyName = "SuperMetroid_Core_Spatial_Extent16_SuperMetroid_Core_Spatial_ImagePixels")]
[JsonSerializable(typeof(global::SuperMetroid.Core.Spatial.Offset16<global::SuperMetroid.Core.Spatial.ImagePixels>), TypeInfoPropertyName = "SuperMetroid_Core_Spatial_Offset16_SuperMetroid_Core_Spatial_ImagePixels")]
[JsonSerializable(typeof(global::SuperMetroid.Core.Spatial.Offset16<global::SuperMetroid.Core.Spatial.RoomPixels>), TypeInfoPropertyName = "SuperMetroid_Core_Spatial_Offset16_SuperMetroid_Core_Spatial_RoomPixels")]
[JsonSerializable(typeof(global::SuperMetroid.Core.Spatial.Position16<global::SuperMetroid.Core.Spatial.ImagePixels>), TypeInfoPropertyName = "SuperMetroid_Core_Spatial_Position16_SuperMetroid_Core_Spatial_ImagePixels")]
[JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, global::SuperMetroid.AssetExtraction.Artwork.ConvertedSheetFrameDocument>), TypeInfoPropertyName = "System_Collections_Generic_Dictionary_string_SuperMetroid_AssetExtraction_Artwork_ConvertedSheetFrameDocument")]
[JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, global::SuperMetroid.Core.Spatial.Offset16<global::SuperMetroid.Core.Spatial.RoomPixels>>), TypeInfoPropertyName = "System_Collections_Generic_Dictionary_string_SuperMetroid_Core_Spatial_Offset16_SuperMetroid_Core_Spatial_RoomPixels")]
[JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.List<string>>), TypeInfoPropertyName = "System_Collections_Generic_Dictionary_string_System_Collections_Generic_List_string")]
[JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, string[]>), TypeInfoPropertyName = "System_Collections_Generic_Dictionary_string_stringA")]
[JsonSerializable(typeof(global::System.Collections.Generic.IReadOnlyList<byte>), TypeInfoPropertyName = "System_Collections_Generic_IReadOnlyList_byte")]
[JsonSerializable(typeof(global::System.Collections.Generic.IReadOnlyList<string>), TypeInfoPropertyName = "System_Collections_Generic_IReadOnlyList_string")]
[JsonSerializable(typeof(global::System.Collections.Generic.IReadOnlyList<ushort>), TypeInfoPropertyName = "System_Collections_Generic_IReadOnlyList_ushort")]
[JsonSerializable(typeof(global::System.Collections.Generic.List<string>), TypeInfoPropertyName = "System_Collections_Generic_List_string")]
[JsonSerializable(typeof(string[]), TypeInfoPropertyName = "stringA")]
internal sealed partial class AssetExtractionJsonContext : JsonSerializerContext;
