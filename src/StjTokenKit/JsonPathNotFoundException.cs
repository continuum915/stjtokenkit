namespace StjTokenKit;

/// <summary>
/// Thrown when a required JSON path cannot be resolved.
/// </summary>
public sealed class JsonPathNotFoundException : InvalidOperationException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="JsonPathNotFoundException"/> class.
    /// </summary>
    /// <param name="path">The missing JSON path.</param>
    public JsonPathNotFoundException(string path)
        : base($"The JSON path '{path}' was not found.")
    {
        Path = path;
    }

    /// <summary>
    /// Gets the missing JSON path.
    /// </summary>
    public string Path { get; }
}
