namespace StjTokenKit;

/// <summary>
/// Provides extension entry points for predictable path selection and typed reads over CLR object graphs.
/// </summary>
public static class DynamicValueExtensions
{
    /// <summary>
    /// Creates a path-aware accessor over the supplied CLR object graph.
    /// </summary>
    /// <param name="root">The root object or dynamic value to read from.</param>
    /// <param name="ignoreCase">When <see langword="true"/>, property and dictionary-key lookup ignores case.</param>
    /// <returns>A configured accessor for the supplied value.</returns>
    public static DynamicValueAccessor AsDynamicValue(this object? root, bool ignoreCase = false) =>
        DynamicValue.From(root, ignoreCase);
}
