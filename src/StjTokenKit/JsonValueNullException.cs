namespace StjTokenKit;

/// <summary>
/// Thrown when a required JSON value resolves to <c>null</c>.
/// </summary>
public sealed class JsonValueNullException : InvalidOperationException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="JsonValueNullException"/> class.
    /// </summary>
    /// <param name="path">The path whose value was null.</param>
    public JsonValueNullException(string path)
        : base($"The JSON value at path '{path}' was null.")
    {
        Path = path;
    }

    /// <summary>
    /// Gets the path whose value was null.
    /// </summary>
    public string Path { get; }
}
