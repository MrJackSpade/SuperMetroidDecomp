namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>What every data class the extractor fills is given, whatever file it is written to.</summary>
internal static class EngineData
{
    /// <summary>Sets values of a data class in turn, as a chain: gives the data back.</summary>
    /// <typeparam name="T">The data class.</typeparam>
    /// <param name="data">The data filled, which is changed in place.</param>
    /// <param name="set">Sets one or more of its values.</param>
    internal static T With<T>(this T data, Action<T> set)
        where T : class
    {
        set(data);
        return data;
    }
}
