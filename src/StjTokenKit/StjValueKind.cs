namespace StjTokenKit;

/// <summary>
/// Represents a DOM-agnostic value kind.
/// </summary>
public enum StjValueKind
{
    /// <summary>
    /// The path does not exist.
    /// </summary>
    Missing,

    /// <summary>
    /// The value is a JSON null.
    /// </summary>
    Null,

    /// <summary>
    /// The value is a JSON object or a CLR object.
    /// </summary>
    Object,

    /// <summary>
    /// The value is a JSON array or a CLR list/array.
    /// </summary>
    Array,

    /// <summary>
    /// The value is a string.
    /// </summary>
    String,

    /// <summary>
    /// The value is a number.
    /// </summary>
    Number,

    /// <summary>
    /// The value is a boolean.
    /// </summary>
    Boolean
}
