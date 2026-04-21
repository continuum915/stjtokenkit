using System.Text.Json;

namespace StjTokenKit;

/// <summary>
/// Provides predictable path selection and typed read helpers for <see cref="JsonElement"/>.
/// </summary>
public static partial class JsonElementExtensions
{
    /// <summary>
    /// Attempts to resolve a dotted JSON path from the current element.
    /// </summary>
    /// <param name="element">The element to read from.</param>
    /// <param name="path">The case-sensitive path to resolve. An empty string selects the current element.</param>
    /// <param name="value">The resolved element when the path exists.</param>
    /// <returns><see langword="true"/> when the path exists; otherwise, <see langword="false"/>.</returns>
    public static bool TrySelect(this JsonElement element, string path, out JsonElement value) =>
        JsonPathNavigator.TrySelect(element, path, out value);

    /// <summary>
    /// Resolves a dotted JSON path from the current element or throws when the path does not exist.
    /// </summary>
    /// <param name="element">The element to read from.</param>
    /// <param name="path">The case-sensitive path to resolve. An empty string selects the current element.</param>
    /// <returns>The resolved element.</returns>
    /// <exception cref="JsonPathNotFoundException">Thrown when the path does not exist.</exception>
    public static JsonElement SelectRequired(this JsonElement element, string path)
    {
        if (!element.TrySelect(path, out var value))
        {
            throw new JsonPathNotFoundException(GetErrorPath(path));
        }

        return value;
    }

    /// <summary>
    /// Determines whether a dotted JSON path exists from the current element.
    /// </summary>
    /// <param name="element">The element to read from.</param>
    /// <param name="path">The case-sensitive path to resolve. An empty string selects the current element.</param>
    /// <returns><see langword="true"/> when the path exists; otherwise, <see langword="false"/>.</returns>
    public static bool Exists(this JsonElement element, string path) =>
        element.TrySelect(path, out _);

    /// <summary>
    /// Determines whether a dotted JSON path resolves to a JSON null value.
    /// </summary>
    /// <param name="element">The element to read from.</param>
    /// <param name="path">The case-sensitive path to resolve. An empty string selects the current element.</param>
    /// <returns><see langword="true"/> when the path exists and resolves to <c>null</c>; otherwise, <see langword="false"/>.</returns>
    public static bool IsNull(this JsonElement element, string path) =>
        element.TrySelect(path, out var value) && value.ValueKind == JsonValueKind.Null;

    /// <summary>
    /// Gets the <see cref="JsonValueKind"/> at a dotted JSON path.
    /// </summary>
    /// <param name="element">The element to read from.</param>
    /// <param name="path">The case-sensitive path to resolve. An empty string selects the current element.</param>
    /// <returns>The resolved <see cref="JsonValueKind"/>, or <see langword="null"/> when the path does not exist.</returns>
    public static JsonValueKind? GetValueKind(this JsonElement element, string path) =>
        element.TrySelect(path, out var value) ? value.ValueKind : null;

    /// <summary>
    /// Gets the <see cref="StjValueKind"/> at a dotted JSON path.
    /// </summary>
    /// <param name="element">The element to read from.</param>
    /// <param name="path">The case-sensitive path to resolve. An empty string selects the current element.</param>
    /// <returns>The resolved <see cref="StjValueKind"/>.</returns>
    public static StjValueKind GetKind(this JsonElement element, string path)
    {
        if (!element.TrySelect(path, out var value))
        {
            return StjValueKind.Missing;
        }

        return value.ValueKind switch
        {
            JsonValueKind.Object => StjValueKind.Object,
            JsonValueKind.Array => StjValueKind.Array,
            JsonValueKind.String => StjValueKind.String,
            JsonValueKind.Number => StjValueKind.Number,
            JsonValueKind.True => StjValueKind.Boolean,
            JsonValueKind.False => StjValueKind.Boolean,
            JsonValueKind.Null => StjValueKind.Null,
            _ => StjValueKind.Missing
        };
    }

    /// <summary>
    /// Attempts to read a string value from a dotted JSON path.
    /// </summary>
    /// <param name="element">The element to read from.</param>
    /// <param name="path">The case-sensitive path to resolve.</param>
    /// <param name="value">The string value when present and readable.</param>
    /// <returns><see langword="true"/> when the value exists, is not null, and is a JSON string; otherwise, <see langword="false"/>.</returns>
    public static bool TryGetString(this JsonElement element, string path, out string? value) =>
        TryGetCore(element, path, TryReadStringValue, out value);

    /// <summary>
    /// Reads a required string value from a dotted JSON path.
    /// </summary>
    /// <param name="element">The element to read from.</param>
    /// <param name="path">The case-sensitive path to resolve.</param>
    /// <returns>The string value.</returns>
    /// <exception cref="JsonPathNotFoundException">Thrown when the path does not exist.</exception>
    /// <exception cref="JsonValueNullException">Thrown when the path resolves to <c>null</c>.</exception>
    /// <exception cref="JsonValueTypeException">Thrown when the value is not a JSON string.</exception>
    public static string GetRequiredString(this JsonElement element, string path) =>
        GetRequiredCore<string?>(element, path, "string", TryReadStringValue)!;

    /// <summary>
    /// Reads a string value from a dotted JSON path or returns a fallback for missing or null values.
    /// </summary>
    /// <param name="element">The element to read from.</param>
    /// <param name="path">The case-sensitive path to resolve.</param>
    /// <param name="defaultValue">The fallback value used when the path is missing or null.</param>
    /// <returns>The string value, or <paramref name="defaultValue"/> when the path is missing or null.</returns>
    /// <exception cref="JsonValueTypeException">Thrown when the value exists but is not a JSON string.</exception>
    public static string? GetStringOrDefault(this JsonElement element, string path, string? defaultValue = default) =>
        GetOrDefaultCore(element, path, defaultValue, "string", TryReadStringValue);

    /// <summary>
    /// Attempts to read a boolean value from a dotted JSON path.
    /// </summary>
    /// <param name="element">The element to read from.</param>
    /// <param name="path">The case-sensitive path to resolve.</param>
    /// <param name="value">The boolean value when present and readable.</param>
    /// <returns><see langword="true"/> when the value exists, is not null, and is a JSON boolean; otherwise, <see langword="false"/>.</returns>
    public static bool TryGetBoolean(this JsonElement element, string path, out bool value) =>
        TryGetCore(element, path, TryReadBooleanValue, out value);

    /// <summary>
    /// Reads a required boolean value from a dotted JSON path.
    /// </summary>
    /// <param name="element">The element to read from.</param>
    /// <param name="path">The case-sensitive path to resolve.</param>
    /// <returns>The boolean value.</returns>
    /// <exception cref="JsonPathNotFoundException">Thrown when the path does not exist.</exception>
    /// <exception cref="JsonValueNullException">Thrown when the path resolves to <c>null</c>.</exception>
    /// <exception cref="JsonValueTypeException">Thrown when the value is not a JSON boolean.</exception>
    public static bool GetRequiredBoolean(this JsonElement element, string path) =>
        GetRequiredCore<bool>(element, path, "boolean", TryReadBooleanValue);

    /// <summary>
    /// Reads a boolean value from a dotted JSON path or returns a fallback for missing or null values.
    /// </summary>
    /// <param name="element">The element to read from.</param>
    /// <param name="path">The case-sensitive path to resolve.</param>
    /// <param name="defaultValue">The fallback value used when the path is missing or null.</param>
    /// <returns>The boolean value, or <paramref name="defaultValue"/> when the path is missing or null.</returns>
    /// <exception cref="JsonValueTypeException">Thrown when the value exists but is not a JSON boolean.</exception>
    public static bool GetBooleanOrDefault(this JsonElement element, string path, bool defaultValue = default) =>
        GetOrDefaultCore(element, path, defaultValue, "boolean", TryReadBooleanValue);

    /// <summary>
    /// Attempts to read a 32-bit integer value from a dotted JSON path.
    /// </summary>
    /// <param name="element">The element to read from.</param>
    /// <param name="path">The case-sensitive path to resolve.</param>
    /// <param name="value">The integer value when present and readable.</param>
    /// <returns><see langword="true"/> when the value exists, is not null, and can be read as an <see cref="int"/>; otherwise, <see langword="false"/>.</returns>
    public static bool TryGetInt32(this JsonElement element, string path, out int value) =>
        TryGetCore(element, path, TryReadInt32Value, out value);

    /// <summary>
    /// Reads a required 32-bit integer value from a dotted JSON path.
    /// </summary>
    /// <param name="element">The element to read from.</param>
    /// <param name="path">The case-sensitive path to resolve.</param>
    /// <returns>The integer value.</returns>
    /// <exception cref="JsonPathNotFoundException">Thrown when the path does not exist.</exception>
    /// <exception cref="JsonValueNullException">Thrown when the path resolves to <c>null</c>.</exception>
    /// <exception cref="JsonValueTypeException">Thrown when the value cannot be read as an <see cref="int"/>.</exception>
    public static int GetRequiredInt32(this JsonElement element, string path) =>
        GetRequiredCore<int>(element, path, "Int32", TryReadInt32Value);

    /// <summary>
    /// Reads a 32-bit integer value from a dotted JSON path or returns a fallback for missing or null values.
    /// </summary>
    /// <param name="element">The element to read from.</param>
    /// <param name="path">The case-sensitive path to resolve.</param>
    /// <param name="defaultValue">The fallback value used when the path is missing or null.</param>
    /// <returns>The integer value, or <paramref name="defaultValue"/> when the path is missing or null.</returns>
    /// <exception cref="JsonValueTypeException">Thrown when the value exists but cannot be read as an <see cref="int"/>.</exception>
    public static int GetInt32OrDefault(this JsonElement element, string path, int defaultValue = default) =>
        GetOrDefaultCore(element, path, defaultValue, "Int32", TryReadInt32Value);

    /// <summary>
    /// Attempts to read a 64-bit integer value from a dotted JSON path.
    /// </summary>
    /// <param name="element">The element to read from.</param>
    /// <param name="path">The case-sensitive path to resolve.</param>
    /// <param name="value">The integer value when present and readable.</param>
    /// <returns><see langword="true"/> when the value exists, is not null, and can be read as a <see cref="long"/>; otherwise, <see langword="false"/>.</returns>
    public static bool TryGetInt64(this JsonElement element, string path, out long value) =>
        TryGetCore(element, path, TryReadInt64Value, out value);

    /// <summary>
    /// Reads a required 64-bit integer value from a dotted JSON path.
    /// </summary>
    /// <param name="element">The element to read from.</param>
    /// <param name="path">The case-sensitive path to resolve.</param>
    /// <returns>The integer value.</returns>
    /// <exception cref="JsonPathNotFoundException">Thrown when the path does not exist.</exception>
    /// <exception cref="JsonValueNullException">Thrown when the path resolves to <c>null</c>.</exception>
    /// <exception cref="JsonValueTypeException">Thrown when the value cannot be read as a <see cref="long"/>.</exception>
    public static long GetRequiredInt64(this JsonElement element, string path) =>
        GetRequiredCore<long>(element, path, "Int64", TryReadInt64Value);

    /// <summary>
    /// Reads a 64-bit integer value from a dotted JSON path or returns a fallback for missing or null values.
    /// </summary>
    /// <param name="element">The element to read from.</param>
    /// <param name="path">The case-sensitive path to resolve.</param>
    /// <param name="defaultValue">The fallback value used when the path is missing or null.</param>
    /// <returns>The integer value, or <paramref name="defaultValue"/> when the path is missing or null.</returns>
    /// <exception cref="JsonValueTypeException">Thrown when the value exists but cannot be read as a <see cref="long"/>.</exception>
    public static long GetInt64OrDefault(this JsonElement element, string path, long defaultValue = default) =>
        GetOrDefaultCore(element, path, defaultValue, "Int64", TryReadInt64Value);

    /// <summary>
    /// Attempts to read a decimal value from a dotted JSON path.
    /// </summary>
    /// <param name="element">The element to read from.</param>
    /// <param name="path">The case-sensitive path to resolve.</param>
    /// <param name="value">The decimal value when present and readable.</param>
    /// <returns><see langword="true"/> when the value exists, is not null, and can be read as a <see cref="decimal"/>; otherwise, <see langword="false"/>.</returns>
    public static bool TryGetDecimal(this JsonElement element, string path, out decimal value) =>
        TryGetCore(element, path, TryReadDecimalValue, out value);

    /// <summary>
    /// Reads a required decimal value from a dotted JSON path.
    /// </summary>
    /// <param name="element">The element to read from.</param>
    /// <param name="path">The case-sensitive path to resolve.</param>
    /// <returns>The decimal value.</returns>
    /// <exception cref="JsonPathNotFoundException">Thrown when the path does not exist.</exception>
    /// <exception cref="JsonValueNullException">Thrown when the path resolves to <c>null</c>.</exception>
    /// <exception cref="JsonValueTypeException">Thrown when the value cannot be read as a <see cref="decimal"/>.</exception>
    public static decimal GetRequiredDecimal(this JsonElement element, string path) =>
        GetRequiredCore<decimal>(element, path, "Decimal", TryReadDecimalValue);

    /// <summary>
    /// Reads a decimal value from a dotted JSON path or returns a fallback for missing or null values.
    /// </summary>
    /// <param name="element">The element to read from.</param>
    /// <param name="path">The case-sensitive path to resolve.</param>
    /// <param name="defaultValue">The fallback value used when the path is missing or null.</param>
    /// <returns>The decimal value, or <paramref name="defaultValue"/> when the path is missing or null.</returns>
    /// <exception cref="JsonValueTypeException">Thrown when the value exists but cannot be read as a <see cref="decimal"/>.</exception>
    public static decimal GetDecimalOrDefault(this JsonElement element, string path, decimal defaultValue = default) =>
        GetOrDefaultCore(element, path, defaultValue, "Decimal", TryReadDecimalValue);

    /// <summary>
    /// Attempts to read a double value from a dotted JSON path.
    /// </summary>
    /// <param name="element">The element to read from.</param>
    /// <param name="path">The case-sensitive path to resolve.</param>
    /// <param name="value">The double value when present and readable.</param>
    /// <returns><see langword="true"/> when the value exists, is not null, and can be read as a <see cref="double"/>; otherwise, <see langword="false"/>.</returns>
    public static bool TryGetDouble(this JsonElement element, string path, out double value) =>
        TryGetCore(element, path, TryReadDoubleValue, out value);

    /// <summary>
    /// Reads a required double value from a dotted JSON path.
    /// </summary>
    /// <param name="element">The element to read from.</param>
    /// <param name="path">The case-sensitive path to resolve.</param>
    /// <returns>The double value.</returns>
    /// <exception cref="JsonPathNotFoundException">Thrown when the path does not exist.</exception>
    /// <exception cref="JsonValueNullException">Thrown when the path resolves to <c>null</c>.</exception>
    /// <exception cref="JsonValueTypeException">Thrown when the value cannot be read as a <see cref="double"/>.</exception>
    public static double GetRequiredDouble(this JsonElement element, string path) =>
        GetRequiredCore<double>(element, path, "Double", TryReadDoubleValue);

    /// <summary>
    /// Reads a double value from a dotted JSON path or returns a fallback for missing or null values.
    /// </summary>
    /// <param name="element">The element to read from.</param>
    /// <param name="path">The case-sensitive path to resolve.</param>
    /// <param name="defaultValue">The fallback value used when the path is missing or null.</param>
    /// <returns>The double value, or <paramref name="defaultValue"/> when the path is missing or null.</returns>
    /// <exception cref="JsonValueTypeException">Thrown when the value exists but cannot be read as a <see cref="double"/>.</exception>
    public static double GetDoubleOrDefault(this JsonElement element, string path, double defaultValue = default) =>
        GetOrDefaultCore(element, path, defaultValue, "Double", TryReadDoubleValue);

    /// <summary>
    /// Attempts to read a <see cref="Guid"/> value from a dotted JSON path.
    /// </summary>
    /// <param name="element">The element to read from.</param>
    /// <param name="path">The case-sensitive path to resolve.</param>
    /// <param name="value">The GUID value when present and readable.</param>
    /// <returns><see langword="true"/> when the value exists, is not null, and can be read as a <see cref="Guid"/>; otherwise, <see langword="false"/>.</returns>
    public static bool TryGetGuid(this JsonElement element, string path, out Guid value) =>
        TryGetCore(element, path, TryReadGuidValue, out value);

    /// <summary>
    /// Reads a required <see cref="Guid"/> value from a dotted JSON path.
    /// </summary>
    /// <param name="element">The element to read from.</param>
    /// <param name="path">The case-sensitive path to resolve.</param>
    /// <returns>The GUID value.</returns>
    /// <exception cref="JsonPathNotFoundException">Thrown when the path does not exist.</exception>
    /// <exception cref="JsonValueNullException">Thrown when the path resolves to <c>null</c>.</exception>
    /// <exception cref="JsonValueTypeException">Thrown when the value cannot be read as a <see cref="Guid"/>.</exception>
    public static Guid GetRequiredGuid(this JsonElement element, string path) =>
        GetRequiredCore<Guid>(element, path, "Guid", TryReadGuidValue);

    /// <summary>
    /// Reads a <see cref="Guid"/> value from a dotted JSON path or returns a fallback for missing or null values.
    /// </summary>
    /// <param name="element">The element to read from.</param>
    /// <param name="path">The case-sensitive path to resolve.</param>
    /// <param name="defaultValue">The fallback value used when the path is missing or null.</param>
    /// <returns>The GUID value, or <paramref name="defaultValue"/> when the path is missing or null.</returns>
    /// <exception cref="JsonValueTypeException">Thrown when the value exists but cannot be read as a <see cref="Guid"/>.</exception>
    public static Guid GetGuidOrDefault(this JsonElement element, string path, Guid defaultValue = default) =>
        GetOrDefaultCore(element, path, defaultValue, "Guid", TryReadGuidValue);

    /// <summary>
    /// Attempts to read a <see cref="DateTime"/> value from a dotted JSON path.
    /// </summary>
    /// <param name="element">The element to read from.</param>
    /// <param name="path">The case-sensitive path to resolve.</param>
    /// <param name="value">The date and time value when present and readable.</param>
    /// <returns><see langword="true"/> when the value exists, is not null, and can be read as a <see cref="DateTime"/>; otherwise, <see langword="false"/>.</returns>
    public static bool TryGetDateTime(this JsonElement element, string path, out DateTime value) =>
        TryGetCore(element, path, TryReadDateTimeValue, out value);

    /// <summary>
    /// Reads a required <see cref="DateTime"/> value from a dotted JSON path.
    /// </summary>
    /// <param name="element">The element to read from.</param>
    /// <param name="path">The case-sensitive path to resolve.</param>
    /// <returns>The date and time value.</returns>
    /// <exception cref="JsonPathNotFoundException">Thrown when the path does not exist.</exception>
    /// <exception cref="JsonValueNullException">Thrown when the path resolves to <c>null</c>.</exception>
    /// <exception cref="JsonValueTypeException">Thrown when the value cannot be read as a <see cref="DateTime"/>.</exception>
    public static DateTime GetRequiredDateTime(this JsonElement element, string path) =>
        GetRequiredCore<DateTime>(element, path, "DateTime", TryReadDateTimeValue);

    /// <summary>
    /// Reads a <see cref="DateTime"/> value from a dotted JSON path or returns a fallback for missing or null values.
    /// </summary>
    /// <param name="element">The element to read from.</param>
    /// <param name="path">The case-sensitive path to resolve.</param>
    /// <param name="defaultValue">The fallback value used when the path is missing or null.</param>
    /// <returns>The date and time value, or <paramref name="defaultValue"/> when the path is missing or null.</returns>
    /// <exception cref="JsonValueTypeException">Thrown when the value exists but cannot be read as a <see cref="DateTime"/>.</exception>
    public static DateTime GetDateTimeOrDefault(this JsonElement element, string path, DateTime defaultValue = default) =>
        GetOrDefaultCore(element, path, defaultValue, "DateTime", TryReadDateTimeValue);

    /// <summary>
    /// Attempts to read a <see cref="DateTimeOffset"/> value from a dotted JSON path.
    /// </summary>
    /// <param name="element">The element to read from.</param>
    /// <param name="path">The case-sensitive path to resolve.</param>
    /// <param name="value">The date and time offset value when present and readable.</param>
    /// <returns><see langword="true"/> when the value exists, is not null, and can be read as a <see cref="DateTimeOffset"/>; otherwise, <see langword="false"/>.</returns>
    public static bool TryGetDateTimeOffset(this JsonElement element, string path, out DateTimeOffset value) =>
        TryGetCore(element, path, TryReadDateTimeOffsetValue, out value);

    /// <summary>
    /// Reads a required <see cref="DateTimeOffset"/> value from a dotted JSON path.
    /// </summary>
    /// <param name="element">The element to read from.</param>
    /// <param name="path">The case-sensitive path to resolve.</param>
    /// <returns>The date and time offset value.</returns>
    /// <exception cref="JsonPathNotFoundException">Thrown when the path does not exist.</exception>
    /// <exception cref="JsonValueNullException">Thrown when the path resolves to <c>null</c>.</exception>
    /// <exception cref="JsonValueTypeException">Thrown when the value cannot be read as a <see cref="DateTimeOffset"/>.</exception>
    public static DateTimeOffset GetRequiredDateTimeOffset(this JsonElement element, string path) =>
        GetRequiredCore<DateTimeOffset>(element, path, "DateTimeOffset", TryReadDateTimeOffsetValue);

    /// <summary>
    /// Reads a <see cref="DateTimeOffset"/> value from a dotted JSON path or returns a fallback for missing or null values.
    /// </summary>
    /// <param name="element">The element to read from.</param>
    /// <param name="path">The case-sensitive path to resolve.</param>
    /// <param name="defaultValue">The fallback value used when the path is missing or null.</param>
    /// <returns>The date and time offset value, or <paramref name="defaultValue"/> when the path is missing or null.</returns>
    /// <exception cref="JsonValueTypeException">Thrown when the value exists but cannot be read as a <see cref="DateTimeOffset"/>.</exception>
    public static DateTimeOffset GetDateTimeOffsetOrDefault(this JsonElement element, string path, DateTimeOffset defaultValue = default) =>
        GetOrDefaultCore(element, path, defaultValue, "DateTimeOffset", TryReadDateTimeOffsetValue);

    /// <summary>
    /// Attempts to deserialize a value from a dotted JSON path using <see cref="JsonSerializer"/>.
    /// </summary>
    /// <typeparam name="T">The target CLR type.</typeparam>
    /// <param name="element">The element to read from.</param>
    /// <param name="path">The case-sensitive path to resolve.</param>
    /// <param name="value">The deserialized value when present and readable.</param>
    /// <param name="options">Optional serializer options.</param>
    /// <returns><see langword="true"/> when the value exists, is not null, and deserializes successfully; otherwise, <see langword="false"/>.</returns>
    public static bool TryGetObject<T>(this JsonElement element, string path, out T value, JsonSerializerOptions? options = null) =>
        TryGetCore(element, path, static (JsonElement selected, out T result, JsonSerializerOptions? serializerOptions) => TryReadObjectValue(selected, serializerOptions, out result), out value, options);

    /// <summary>
    /// Deserializes a required value from a dotted JSON path using <see cref="JsonSerializer"/>.
    /// </summary>
    /// <typeparam name="T">The target CLR type.</typeparam>
    /// <param name="element">The element to read from.</param>
    /// <param name="path">The case-sensitive path to resolve.</param>
    /// <param name="options">Optional serializer options.</param>
    /// <returns>The deserialized value.</returns>
    /// <exception cref="JsonPathNotFoundException">Thrown when the path does not exist.</exception>
    /// <exception cref="JsonValueNullException">Thrown when the path resolves to <c>null</c>.</exception>
    /// <exception cref="JsonValueTypeException">Thrown when the value cannot be deserialized as <typeparamref name="T"/>.</exception>
    public static T GetRequiredObject<T>(this JsonElement element, string path, JsonSerializerOptions? options = null) =>
        GetRequiredCore(element, path, GetExpectedTypeName<T>(), static (JsonElement selected, out T result, JsonSerializerOptions? serializerOptions) => TryReadObjectValue(selected, serializerOptions, out result), options);

    /// <summary>
    /// Deserializes a value from a dotted JSON path or returns a fallback for missing or null values.
    /// </summary>
    /// <typeparam name="T">The target CLR type.</typeparam>
    /// <param name="element">The element to read from.</param>
    /// <param name="path">The case-sensitive path to resolve.</param>
    /// <param name="defaultValue">The fallback value used when the path is missing or null.</param>
    /// <param name="options">Optional serializer options.</param>
    /// <returns>The deserialized value, or <paramref name="defaultValue"/> when the path is missing or null.</returns>
    /// <exception cref="JsonValueTypeException">Thrown when the value exists but cannot be deserialized as <typeparamref name="T"/>.</exception>
    public static T GetObjectOrDefault<T>(this JsonElement element, string path, T defaultValue = default!, JsonSerializerOptions? options = null) =>
        GetOrDefaultCore(element, path, defaultValue, GetExpectedTypeName<T>(), static (JsonElement selected, out T result, JsonSerializerOptions? serializerOptions) => TryReadObjectValue(selected, serializerOptions, out result), options);

    /// <summary>
    /// Gets the number of elements in a JSON array at a dotted JSON path.
    /// </summary>
    /// <param name="element">The element to read from.</param>
    /// <param name="path">The case-sensitive path to resolve.</param>
    /// <returns>The element count, or <see langword="null"/> when the path does not exist or is not an array.</returns>
    public static int? GetArrayLength(this JsonElement element, string path)
    {
        ArgumentNullException.ThrowIfNull(path);
        if (!JsonPathNavigator.TrySelect(element, path, out var selected) || selected.ValueKind != JsonValueKind.Array)
            return null;
        return selected.GetArrayLength();
    }

    /// <summary>
    /// Attempts to deserialize a JSON array at a dotted path as <typeparamref name="T"/>[].
    /// </summary>
    /// <returns><see langword="true"/> when the path exists, is not null, is a JSON array, and all elements deserialize successfully.</returns>
    public static bool TryGetArray<T>(this JsonElement element, string path, out T[]? value, JsonSerializerOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(path);

        if (!JsonPathNavigator.TrySelect(element, path, out var selected) || selected.ValueKind == JsonValueKind.Null)
        {
            value = null;
            return false;
        }

        if (selected.ValueKind != JsonValueKind.Array)
        {
            value = null;
            return false;
        }

        return TryReadArrayValue<T>(selected, options, out value);
    }

    /// <summary>
    /// Deserializes a required JSON array at a dotted path as <typeparamref name="T"/>[].
    /// </summary>
    /// <exception cref="JsonPathNotFoundException">Thrown when the path does not exist.</exception>
    /// <exception cref="JsonValueNullException">Thrown when the path resolves to <c>null</c>.</exception>
    /// <exception cref="JsonValueTypeException">Thrown when the value is not a JSON array or elements cannot be deserialized as <typeparamref name="T"/>.</exception>
    public static T[] GetRequiredArray<T>(this JsonElement element, string path, JsonSerializerOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(path);

        if (!JsonPathNavigator.TrySelect(element, path, out var selected))
            throw new JsonPathNotFoundException(GetErrorPath(path));

        if (selected.ValueKind == JsonValueKind.Null)
            throw new JsonValueNullException(GetErrorPath(path));

        if (selected.ValueKind != JsonValueKind.Array)
            throw new JsonValueTypeException(GetErrorPath(path), "Array", selected.ValueKind);

        if (!TryReadArrayValue<T>(selected, options, out var value))
            throw new JsonValueTypeException(GetErrorPath(path), typeof(T[]).Name, selected.ValueKind);

        return value!;
    }

    /// <summary>
    /// Deserializes a JSON array at a dotted path as <typeparamref name="T"/>[] or returns a fallback for missing or null values.
    /// </summary>
    /// <exception cref="JsonValueTypeException">Thrown when the value exists but is not a JSON array or elements cannot be deserialized as <typeparamref name="T"/>.</exception>
    public static T[]? GetArrayOrDefault<T>(this JsonElement element, string path, T[]? defaultValue = null, JsonSerializerOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(path);

        if (!JsonPathNavigator.TrySelect(element, path, out var selected) || selected.ValueKind == JsonValueKind.Null)
            return defaultValue;

        if (selected.ValueKind != JsonValueKind.Array)
            throw new JsonValueTypeException(GetErrorPath(path), "Array", selected.ValueKind);

        if (!TryReadArrayValue<T>(selected, options, out var value))
            throw new JsonValueTypeException(GetErrorPath(path), typeof(T[]).Name, selected.ValueKind);

        return value;
    }

    private static bool TryReadArrayValue<T>(JsonElement element, JsonSerializerOptions? options, out T[]? value)
    {
        try
        {
            value = JsonSerializer.Deserialize<T[]>(element, options);
            return value is not null;
        }
        catch (JsonException)
        {
            value = null;
            return false;
        }
        catch (NotSupportedException)
        {
            value = null;
            return false;
        }
    }

    /// <summary>
    /// Attempts to read a nullable string value from a dotted JSON path.
    /// </summary>
    public static bool TryGetNullableString(this JsonElement element, string path, out string? value)
    {
        ArgumentNullException.ThrowIfNull(path);

        if (!JsonPathNavigator.TrySelect(element, path, out var selected))
        {
            value = null;
            return false;
        }

        if (selected.ValueKind == JsonValueKind.Null)
        {
            value = null;
            return true;
        }

        return TryReadStringValue(selected, out value);
    }

    /// <summary>
    /// Reads a required nullable string value from a dotted JSON path.
    /// </summary>
    public static string? GetRequiredNullableString(this JsonElement element, string path)
    {
        ArgumentNullException.ThrowIfNull(path);

        if (!JsonPathNavigator.TrySelect(element, path, out var selected))
        {
            throw new JsonPathNotFoundException(GetErrorPath(path));
        }

        if (selected.ValueKind == JsonValueKind.Null)
        {
            return null;
        }

        if (!TryReadStringValue(selected, out var value))
        {
            throw new JsonValueTypeException(GetErrorPath(path), "string", selected.ValueKind);
        }

        return value;
    }

    /// <summary>
    /// Attempts to read a nullable boolean value from a dotted JSON path.
    /// </summary>
    public static bool TryGetNullableBoolean(this JsonElement element, string path, out bool? value) =>
        TryGetNullableCore(element, path, TryReadBooleanValue, out value);

    /// <summary>
    /// Reads a required nullable boolean value from a dotted JSON path.
    /// </summary>
    public static bool? GetRequiredNullableBoolean(this JsonElement element, string path) =>
        GetRequiredNullableCore<bool>(element, path, "boolean", TryReadBooleanValue);

    /// <summary>
    /// Attempts to read a nullable 32-bit integer value from a dotted JSON path.
    /// </summary>
    public static bool TryGetNullableInt32(this JsonElement element, string path, out int? value) =>
        TryGetNullableCore(element, path, TryReadInt32Value, out value);

    /// <summary>
    /// Reads a required nullable 32-bit integer value from a dotted JSON path.
    /// </summary>
    public static int? GetRequiredNullableInt32(this JsonElement element, string path) =>
        GetRequiredNullableCore<int>(element, path, "Int32", TryReadInt32Value);

    /// <summary>
    /// Attempts to read a nullable 64-bit integer value from a dotted JSON path.
    /// </summary>
    public static bool TryGetNullableInt64(this JsonElement element, string path, out long? value) =>
        TryGetNullableCore(element, path, TryReadInt64Value, out value);

    /// <summary>
    /// Reads a required nullable 64-bit integer value from a dotted JSON path.
    /// </summary>
    public static long? GetRequiredNullableInt64(this JsonElement element, string path) =>
        GetRequiredNullableCore<long>(element, path, "Int64", TryReadInt64Value);

    /// <summary>
    /// Attempts to read a nullable decimal value from a dotted JSON path.
    /// </summary>
    public static bool TryGetNullableDecimal(this JsonElement element, string path, out decimal? value) =>
        TryGetNullableCore(element, path, TryReadDecimalValue, out value);

    /// <summary>
    /// Reads a required nullable decimal value from a dotted JSON path.
    /// </summary>
    public static decimal? GetRequiredNullableDecimal(this JsonElement element, string path) =>
        GetRequiredNullableCore<decimal>(element, path, "Decimal", TryReadDecimalValue);

    /// <summary>
    /// Attempts to read a nullable double value from a dotted JSON path.
    /// </summary>
    public static bool TryGetNullableDouble(this JsonElement element, string path, out double? value) =>
        TryGetNullableCore(element, path, TryReadDoubleValue, out value);

    /// <summary>
    /// Reads a required nullable double value from a dotted JSON path.
    /// </summary>
    public static double? GetRequiredNullableDouble(this JsonElement element, string path) =>
        GetRequiredNullableCore<double>(element, path, "Double", TryReadDoubleValue);

    /// <summary>
    /// Attempts to read a nullable <see cref="Guid"/> value from a dotted JSON path.
    /// </summary>
    public static bool TryGetNullableGuid(this JsonElement element, string path, out Guid? value) =>
        TryGetNullableCore(element, path, TryReadGuidValue, out value);

    /// <summary>
    /// Reads a required nullable <see cref="Guid"/> value from a dotted JSON path.
    /// </summary>
    public static Guid? GetRequiredNullableGuid(this JsonElement element, string path) =>
        GetRequiredNullableCore<Guid>(element, path, "Guid", TryReadGuidValue);

    /// <summary>
    /// Attempts to read a nullable <see cref="DateTime"/> value from a dotted JSON path.
    /// </summary>
    public static bool TryGetNullableDateTime(this JsonElement element, string path, out DateTime? value) =>
        TryGetNullableCore(element, path, TryReadDateTimeValue, out value);

    /// <summary>
    /// Reads a required nullable <see cref="DateTime"/> value from a dotted JSON path.
    /// </summary>
    public static DateTime? GetRequiredNullableDateTime(this JsonElement element, string path) =>
        GetRequiredNullableCore<DateTime>(element, path, "DateTime", TryReadDateTimeValue);

    /// <summary>
    /// Attempts to read a nullable <see cref="DateTimeOffset"/> value from a dotted JSON path.
    /// </summary>
    public static bool TryGetNullableDateTimeOffset(this JsonElement element, string path, out DateTimeOffset? value) =>
        TryGetNullableCore(element, path, TryReadDateTimeOffsetValue, out value);

    /// <summary>
    /// Reads a required nullable <see cref="DateTimeOffset"/> value from a dotted JSON path.
    /// </summary>
    public static DateTimeOffset? GetRequiredNullableDateTimeOffset(this JsonElement element, string path) =>
        GetRequiredNullableCore<DateTimeOffset>(element, path, "DateTimeOffset", TryReadDateTimeOffsetValue);

    private static bool TryGetNullableCore<T>(JsonElement element, string path, TryReadValue<T> reader, out T? value)
        where T : struct
    {
        ArgumentNullException.ThrowIfNull(path);

        if (!JsonPathNavigator.TrySelect(element, path, out var selected))
        {
            value = null;
            return false;
        }

        if (selected.ValueKind == JsonValueKind.Null)
        {
            value = null;
            return true;
        }

        if (reader(selected, out var result))
        {
            value = result;
            return true;
        }

        value = null;
        return false;
    }

    private static T? GetRequiredNullableCore<T>(JsonElement element, string path, string expectedType, TryReadValue<T> reader)
        where T : struct
    {
        ArgumentNullException.ThrowIfNull(path);

        if (!JsonPathNavigator.TrySelect(element, path, out var selected))
        {
            throw new JsonPathNotFoundException(GetErrorPath(path));
        }

        if (selected.ValueKind == JsonValueKind.Null)
        {
            return null;
        }

        if (!reader(selected, out var value))
        {
            throw new JsonValueTypeException(GetErrorPath(path), expectedType, selected.ValueKind);
        }

        return value;
    }

    private static bool TryGetCore<T>(JsonElement element, string path, TryReadValue<T> reader, out T value)
    {
        ArgumentNullException.ThrowIfNull(path);

        if (!JsonPathNavigator.TrySelect(element, path, out var selected) || selected.ValueKind == JsonValueKind.Null)
        {
            value = default!;
            return false;
        }

        return reader(selected, out value);
    }

    private static bool TryGetCore<T, TState>(JsonElement element, string path, TryReadValue<T, TState> reader, out T value, TState state)
    {
        ArgumentNullException.ThrowIfNull(path);

        if (!JsonPathNavigator.TrySelect(element, path, out var selected) || selected.ValueKind == JsonValueKind.Null)
        {
            value = default!;
            return false;
        }

        return reader(selected, out value, state);
    }

    private static T GetRequiredCore<T>(JsonElement element, string path, string expectedType, TryReadValue<T> reader)
    {
        ArgumentNullException.ThrowIfNull(path);

        if (!JsonPathNavigator.TrySelect(element, path, out var selected))
        {
            throw new JsonPathNotFoundException(GetErrorPath(path));
        }

        if (selected.ValueKind == JsonValueKind.Null)
        {
            throw new JsonValueNullException(GetErrorPath(path));
        }

        if (!reader(selected, out var value))
        {
            throw new JsonValueTypeException(GetErrorPath(path), expectedType, selected.ValueKind);
        }

        return value;
    }

    private static T GetRequiredCore<T, TState>(JsonElement element, string path, string expectedType, TryReadValue<T, TState> reader, TState state)
    {
        ArgumentNullException.ThrowIfNull(path);

        if (!JsonPathNavigator.TrySelect(element, path, out var selected))
        {
            throw new JsonPathNotFoundException(GetErrorPath(path));
        }

        if (selected.ValueKind == JsonValueKind.Null)
        {
            throw new JsonValueNullException(GetErrorPath(path));
        }

        if (!reader(selected, out var value, state))
        {
            throw new JsonValueTypeException(GetErrorPath(path), expectedType, selected.ValueKind);
        }

        return value;
    }

    private static T GetOrDefaultCore<T>(JsonElement element, string path, T defaultValue, string expectedType, TryReadValue<T> reader)
    {
        ArgumentNullException.ThrowIfNull(path);

        if (!JsonPathNavigator.TrySelect(element, path, out var selected) || selected.ValueKind == JsonValueKind.Null)
        {
            return defaultValue;
        }

        if (!reader(selected, out var value))
        {
            throw new JsonValueTypeException(GetErrorPath(path), expectedType, selected.ValueKind);
        }

        return value;
    }

    private static T GetOrDefaultCore<T, TState>(JsonElement element, string path, T defaultValue, string expectedType, TryReadValue<T, TState> reader, TState state)
    {
        ArgumentNullException.ThrowIfNull(path);

        if (!JsonPathNavigator.TrySelect(element, path, out var selected) || selected.ValueKind == JsonValueKind.Null)
        {
            return defaultValue;
        }

        if (!reader(selected, out var value, state))
        {
            throw new JsonValueTypeException(GetErrorPath(path), expectedType, selected.ValueKind);
        }

        return value;
    }

    private static bool TryReadStringValue(JsonElement element, out string? value)
    {
        if (element.ValueKind == JsonValueKind.String)
        {
            value = element.GetString();
            return true;
        }

        value = default;
        return false;
    }

    private static bool TryReadBooleanValue(JsonElement element, out bool value)
    {
        if (element.ValueKind is JsonValueKind.True or JsonValueKind.False)
        {
            value = element.GetBoolean();
            return true;
        }

        value = default;
        return false;
    }

    private static bool TryReadInt32Value(JsonElement element, out int value)
    {
        if (element.ValueKind == JsonValueKind.Number)
        {
            return element.TryGetInt32(out value);
        }

        value = default;
        return false;
    }

    private static bool TryReadInt64Value(JsonElement element, out long value)
    {
        if (element.ValueKind == JsonValueKind.Number)
        {
            return element.TryGetInt64(out value);
        }

        value = default;
        return false;
    }

    private static bool TryReadDecimalValue(JsonElement element, out decimal value)
    {
        if (element.ValueKind == JsonValueKind.Number)
        {
            return element.TryGetDecimal(out value);
        }

        value = default;
        return false;
    }

    private static bool TryReadDoubleValue(JsonElement element, out double value)
    {
        if (element.ValueKind == JsonValueKind.Number)
        {
            return element.TryGetDouble(out value);
        }

        value = default;
        return false;
    }

    private static bool TryReadGuidValue(JsonElement element, out Guid value)
    {
        if (element.ValueKind == JsonValueKind.String)
        {
            return element.TryGetGuid(out value);
        }

        value = default;
        return false;
    }

    private static bool TryReadDateTimeValue(JsonElement element, out DateTime value)
    {
        if (element.ValueKind == JsonValueKind.String)
        {
            return element.TryGetDateTime(out value);
        }

        value = default;
        return false;
    }

    private static bool TryReadDateTimeOffsetValue(JsonElement element, out DateTimeOffset value)
    {
        if (element.ValueKind == JsonValueKind.String)
        {
            return element.TryGetDateTimeOffset(out value);
        }

        value = default;
        return false;
    }

    private static bool TryReadObjectValue<T>(JsonElement element, JsonSerializerOptions? options, out T value)
    {
        try
        {
            var deserialized = JsonSerializer.Deserialize<T>(element, options);

            if (deserialized is null)
            {
                value = default!;
                return false;
            }

            value = deserialized;
            return true;
        }
        catch (JsonException)
        {
            value = default!;
            return false;
        }
        catch (NotSupportedException)
        {
            value = default!;
            return false;
        }
    }

    private static string GetErrorPath(string path) => path.Length == 0 ? "$" : path;

    private static string GetExpectedTypeName<T>() => typeof(T).FullName ?? typeof(T).Name;

    private delegate bool TryReadValue<T>(JsonElement element, out T value);

    private delegate bool TryReadValue<T, in TState>(JsonElement element, out T value, TState state);
}
