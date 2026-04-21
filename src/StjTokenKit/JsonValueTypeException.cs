using System.Text.Json;

namespace StjTokenKit;

/// <summary>
/// Thrown when a JSON value exists but cannot be read as the requested type.
/// </summary>
public sealed class JsonValueTypeException : InvalidOperationException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="JsonValueTypeException"/> class.
    /// </summary>
    /// <param name="path">The JSON path that was read.</param>
    /// <param name="expectedType">The expected CLR type or semantic type name.</param>
    /// <param name="actualKind">The actual JSON value kind encountered.</param>
    public JsonValueTypeException(string path, string expectedType, JsonValueKind actualKind)
        : base($"The JSON value at path '{path}' could not be read as {expectedType}. Actual value kind: {actualKind}.")
    {
        Path = path;
        ExpectedType = expectedType;
        ActualType = actualKind.ToString();
        ActualKind = actualKind;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="JsonValueTypeException"/> class for non-System.Text.Json token models.
    /// </summary>
    /// <param name="path">The JSON path that was read.</param>
    /// <param name="expectedType">The expected CLR type or semantic type name.</param>
    /// <param name="actualType">The actual JSON token type encountered.</param>
    public JsonValueTypeException(string path, string expectedType, string actualType)
        : base($"The JSON value at path '{path}' could not be read as {expectedType}. Actual value type: {actualType}.")
    {
        Path = path;
        ExpectedType = expectedType;
        ActualType = actualType;
    }

    /// <summary>
    /// Gets the JSON path that was read.
    /// </summary>
    public string Path { get; }

    /// <summary>
    /// Gets the expected type name.
    /// </summary>
    public string ExpectedType { get; }

    /// <summary>
    /// Gets the actual JSON value kind encountered.
    /// </summary>
    public JsonValueKind ActualKind { get; }

    /// <summary>
    /// Gets the actual JSON token kind or type name encountered.
    /// </summary>
    public string ActualType { get; }
}
