using System.Globalization;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace StjTokenKit;

/// <summary>
/// Provides predictable path selection and typed read helpers for <see cref="JToken"/>.
/// </summary>
public static class JTokenExtensions
{
    /// <summary>
    /// Attempts to resolve a dotted JSON path from the current token.
    /// </summary>
    /// <param name="token">The token to read from.</param>
    /// <param name="path">The case-sensitive path to resolve. An empty string selects the current token.</param>
    /// <param name="value">The resolved token when the path exists.</param>
    /// <returns><see langword="true"/> when the path exists; otherwise, <see langword="false"/>.</returns>
    public static bool TrySelect(this JToken token, string path, out JToken? value) =>
        JTokenPathNavigator.TrySelect(token, path, out value);

    /// <summary>
    /// Resolves a dotted JSON path from the current token or throws when the path does not exist.
    /// </summary>
    /// <param name="token">The token to read from.</param>
    /// <param name="path">The case-sensitive path to resolve. An empty string selects the current token.</param>
    /// <returns>The resolved token.</returns>
    /// <exception cref="JsonPathNotFoundException">Thrown when the path does not exist.</exception>
    public static JToken SelectRequired(this JToken token, string path)
    {
        if (!token.TrySelect(path, out var value))
        {
            throw new JsonPathNotFoundException(GetErrorPath(path));
        }

        return value!;
    }

    /// <summary>
    /// Determines whether a dotted JSON path exists from the current token.
    /// </summary>
    public static bool Exists(this JToken token, string path) =>
        token.TrySelect(path, out _);

    /// <summary>
    /// Determines whether a dotted JSON path resolves to a JSON null value.
    /// </summary>
    public static bool IsNull(this JToken token, string path) =>
        token.TrySelect(path, out var value) && value!.Type == JTokenType.Null;

    /// <summary>
    /// Gets the <see cref="JTokenType"/> at a dotted JSON path.
    /// </summary>
    public static JTokenType? GetTokenType(this JToken token, string path) =>
        token.TrySelect(path, out var value) ? value!.Type : null;

    /// <summary>
    /// Gets the <see cref="StjValueKind"/> at a dotted JSON path.
    /// </summary>
    /// <param name="token">The token to read from.</param>
    /// <param name="path">The case-sensitive path to resolve. An empty string selects the current token.</param>
    /// <returns>The resolved <see cref="StjValueKind"/>.</returns>
    public static StjValueKind GetKind(this JToken token, string path)
    {
        if (!token.TrySelect(path, out var value))
        {
            return StjValueKind.Missing;
        }

        return value!.Type switch
        {
            JTokenType.Object => StjValueKind.Object,
            JTokenType.Array => StjValueKind.Array,
            JTokenType.String => StjValueKind.String,
            JTokenType.Integer => StjValueKind.Number,
            JTokenType.Float => StjValueKind.Number,
            JTokenType.Boolean => StjValueKind.Boolean,
            JTokenType.Null => StjValueKind.Null,
            JTokenType.Undefined => StjValueKind.Missing,
            _ => StjValueKind.Object // Default to object for complex types if not explicitly mapped
        };
    }

    /// <summary>
    /// Attempts to read a string value from a dotted JSON path.
    /// </summary>
    public static bool TryGetString(this JToken token, string path, out string? value) =>
        TryGetCore(token, path, TryReadStringValue, out value);

    /// <summary>
    /// Reads a required string value from a dotted JSON path.
    /// </summary>
    public static string GetRequiredString(this JToken token, string path) =>
        GetRequiredCore<string?>(token, path, "string", TryReadStringValue)!;

    /// <summary>
    /// Reads a string value from a dotted JSON path or returns a fallback for missing or null values.
    /// </summary>
    public static string? GetStringOrDefault(this JToken token, string path, string? defaultValue = default) =>
        GetOrDefaultCore(token, path, defaultValue, "string", TryReadStringValue);

    /// <summary>
    /// Attempts to read a boolean value from a dotted JSON path.
    /// </summary>
    public static bool TryGetBoolean(this JToken token, string path, out bool value) =>
        TryGetCore(token, path, TryReadBooleanValue, out value);

    /// <summary>
    /// Reads a required boolean value from a dotted JSON path.
    /// </summary>
    public static bool GetRequiredBoolean(this JToken token, string path) =>
        GetRequiredCore<bool>(token, path, "boolean", TryReadBooleanValue);

    /// <summary>
    /// Reads a boolean value from a dotted JSON path or returns a fallback for missing or null values.
    /// </summary>
    public static bool GetBooleanOrDefault(this JToken token, string path, bool defaultValue = default) =>
        GetOrDefaultCore(token, path, defaultValue, "boolean", TryReadBooleanValue);

    /// <summary>
    /// Attempts to read a 32-bit integer value from a dotted JSON path.
    /// </summary>
    public static bool TryGetInt32(this JToken token, string path, out int value) =>
        TryGetCore(token, path, TryReadInt32Value, out value);

    /// <summary>
    /// Reads a required 32-bit integer value from a dotted JSON path.
    /// </summary>
    public static int GetRequiredInt32(this JToken token, string path) =>
        GetRequiredCore<int>(token, path, "Int32", TryReadInt32Value);

    /// <summary>
    /// Reads a 32-bit integer value from a dotted JSON path or returns a fallback for missing or null values.
    /// </summary>
    public static int GetInt32OrDefault(this JToken token, string path, int defaultValue = default) =>
        GetOrDefaultCore(token, path, defaultValue, "Int32", TryReadInt32Value);

    /// <summary>
    /// Attempts to read a 64-bit integer value from a dotted JSON path.
    /// </summary>
    public static bool TryGetInt64(this JToken token, string path, out long value) =>
        TryGetCore(token, path, TryReadInt64Value, out value);

    /// <summary>
    /// Reads a required 64-bit integer value from a dotted JSON path.
    /// </summary>
    public static long GetRequiredInt64(this JToken token, string path) =>
        GetRequiredCore<long>(token, path, "Int64", TryReadInt64Value);

    /// <summary>
    /// Reads a 64-bit integer value from a dotted JSON path or returns a fallback for missing or null values.
    /// </summary>
    public static long GetInt64OrDefault(this JToken token, string path, long defaultValue = default) =>
        GetOrDefaultCore(token, path, defaultValue, "Int64", TryReadInt64Value);

    /// <summary>
    /// Attempts to read a decimal value from a dotted JSON path.
    /// </summary>
    public static bool TryGetDecimal(this JToken token, string path, out decimal value) =>
        TryGetCore(token, path, TryReadDecimalValue, out value);

    /// <summary>
    /// Reads a required decimal value from a dotted JSON path.
    /// </summary>
    public static decimal GetRequiredDecimal(this JToken token, string path) =>
        GetRequiredCore<decimal>(token, path, "Decimal", TryReadDecimalValue);

    /// <summary>
    /// Reads a decimal value from a dotted JSON path or returns a fallback for missing or null values.
    /// </summary>
    public static decimal GetDecimalOrDefault(this JToken token, string path, decimal defaultValue = default) =>
        GetOrDefaultCore(token, path, defaultValue, "Decimal", TryReadDecimalValue);

    /// <summary>
    /// Attempts to read a double value from a dotted JSON path.
    /// </summary>
    public static bool TryGetDouble(this JToken token, string path, out double value) =>
        TryGetCore(token, path, TryReadDoubleValue, out value);

    /// <summary>
    /// Reads a required double value from a dotted JSON path.
    /// </summary>
    public static double GetRequiredDouble(this JToken token, string path) =>
        GetRequiredCore<double>(token, path, "Double", TryReadDoubleValue);

    /// <summary>
    /// Reads a double value from a dotted JSON path or returns a fallback for missing or null values.
    /// </summary>
    public static double GetDoubleOrDefault(this JToken token, string path, double defaultValue = default) =>
        GetOrDefaultCore(token, path, defaultValue, "Double", TryReadDoubleValue);

    /// <summary>
    /// Attempts to read a <see cref="Guid"/> value from a dotted JSON path.
    /// </summary>
    public static bool TryGetGuid(this JToken token, string path, out Guid value) =>
        TryGetCore(token, path, TryReadGuidValue, out value);

    /// <summary>
    /// Reads a required <see cref="Guid"/> value from a dotted JSON path.
    /// </summary>
    public static Guid GetRequiredGuid(this JToken token, string path) =>
        GetRequiredCore<Guid>(token, path, "Guid", TryReadGuidValue);

    /// <summary>
    /// Reads a <see cref="Guid"/> value from a dotted JSON path or returns a fallback for missing or null values.
    /// </summary>
    public static Guid GetGuidOrDefault(this JToken token, string path, Guid defaultValue = default) =>
        GetOrDefaultCore(token, path, defaultValue, "Guid", TryReadGuidValue);

    /// <summary>
    /// Attempts to read a <see cref="DateTime"/> value from a dotted JSON path.
    /// </summary>
    public static bool TryGetDateTime(this JToken token, string path, out DateTime value) =>
        TryGetCore(token, path, TryReadDateTimeValue, out value);

    /// <summary>
    /// Reads a required <see cref="DateTime"/> value from a dotted JSON path.
    /// </summary>
    public static DateTime GetRequiredDateTime(this JToken token, string path) =>
        GetRequiredCore<DateTime>(token, path, "DateTime", TryReadDateTimeValue);

    /// <summary>
    /// Reads a <see cref="DateTime"/> value from a dotted JSON path or returns a fallback for missing or null values.
    /// </summary>
    public static DateTime GetDateTimeOrDefault(this JToken token, string path, DateTime defaultValue = default) =>
        GetOrDefaultCore(token, path, defaultValue, "DateTime", TryReadDateTimeValue);

    /// <summary>
    /// Attempts to read a <see cref="DateTimeOffset"/> value from a dotted JSON path.
    /// </summary>
    public static bool TryGetDateTimeOffset(this JToken token, string path, out DateTimeOffset value) =>
        TryGetCore(token, path, TryReadDateTimeOffsetValue, out value);

    /// <summary>
    /// Reads a required <see cref="DateTimeOffset"/> value from a dotted JSON path.
    /// </summary>
    public static DateTimeOffset GetRequiredDateTimeOffset(this JToken token, string path) =>
        GetRequiredCore<DateTimeOffset>(token, path, "DateTimeOffset", TryReadDateTimeOffsetValue);

    /// <summary>
    /// Reads a <see cref="DateTimeOffset"/> value from a dotted JSON path or returns a fallback for missing or null values.
    /// </summary>
    public static DateTimeOffset GetDateTimeOffsetOrDefault(this JToken token, string path, DateTimeOffset defaultValue = default) =>
        GetOrDefaultCore(token, path, defaultValue, "DateTimeOffset", TryReadDateTimeOffsetValue);

    /// <summary>
    /// Attempts to deserialize a value from a dotted JSON path using <see cref="JsonSerializer"/>.
    /// </summary>
    public static bool TryGetObject<T>(this JToken token, string path, out T value, JsonSerializer? serializer = null) =>
        TryGetCore(token, path, static (JToken selected, out T result, JsonSerializer? effectiveSerializer) => TryReadObjectValue(selected, effectiveSerializer, out result), out value, serializer);

    /// <summary>
    /// Deserializes a required value from a dotted JSON path using <see cref="JsonSerializer"/>.
    /// </summary>
    public static T GetRequiredObject<T>(this JToken token, string path, JsonSerializer? serializer = null) =>
        GetRequiredCore(token, path, GetExpectedTypeName<T>(), static (JToken selected, out T result, JsonSerializer? effectiveSerializer) => TryReadObjectValue(selected, effectiveSerializer, out result), serializer);

    /// <summary>
    /// Deserializes a value from a dotted JSON path or returns a fallback for missing or null values.
    /// </summary>
    public static T GetObjectOrDefault<T>(this JToken token, string path, T defaultValue = default!, JsonSerializer? serializer = null) =>
        GetOrDefaultCore(token, path, defaultValue, GetExpectedTypeName<T>(), static (JToken selected, out T result, JsonSerializer? effectiveSerializer) => TryReadObjectValue(selected, effectiveSerializer, out result), serializer);

    /// <summary>
    /// Gets the number of elements in a JSON array at a dotted JSON path.
    /// </summary>
    /// <returns>The element count, or <see langword="null"/> when the path does not exist or is not an array.</returns>
    public static int? GetArrayLength(this JToken token, string path)
    {
        ArgumentNullException.ThrowIfNull(token);
        ArgumentNullException.ThrowIfNull(path);
        if (!JTokenPathNavigator.TrySelect(token, path, out var selected) || selected!.Type != JTokenType.Array)
            return null;
        return ((JArray)selected).Count;
    }

    /// <summary>
    /// Attempts to deserialize a JSON array at a dotted path as <typeparamref name="T"/>[].
    /// </summary>
    /// <returns><see langword="true"/> when the path exists, is not null, is a JSON array, and all elements deserialize successfully.</returns>
    public static bool TryGetArray<T>(this JToken token, string path, out T[]? value, JsonSerializer? serializer = null)
    {
        ArgumentNullException.ThrowIfNull(token);
        ArgumentNullException.ThrowIfNull(path);

        if (!JTokenPathNavigator.TrySelect(token, path, out var selected) || selected!.Type == JTokenType.Null)
        {
            value = null;
            return false;
        }

        if (selected.Type != JTokenType.Array)
        {
            value = null;
            return false;
        }

        return TryReadArrayValue<T>(selected, serializer, out value);
    }

    /// <summary>
    /// Deserializes a required JSON array at a dotted path as <typeparamref name="T"/>[].
    /// </summary>
    /// <exception cref="JsonPathNotFoundException">Thrown when the path does not exist.</exception>
    /// <exception cref="JsonValueNullException">Thrown when the path resolves to <c>null</c>.</exception>
    /// <exception cref="JsonValueTypeException">Thrown when the value is not a JSON array or elements cannot be deserialized as <typeparamref name="T"/>.</exception>
    public static T[] GetRequiredArray<T>(this JToken token, string path, JsonSerializer? serializer = null)
    {
        ArgumentNullException.ThrowIfNull(token);
        ArgumentNullException.ThrowIfNull(path);

        if (!JTokenPathNavigator.TrySelect(token, path, out var selected))
            throw new JsonPathNotFoundException(GetErrorPath(path));

        if (selected!.Type == JTokenType.Null)
            throw new JsonValueNullException(GetErrorPath(path));

        if (selected.Type != JTokenType.Array)
            throw new JsonValueTypeException(GetErrorPath(path), "Array", selected.Type.ToString());

        if (!TryReadArrayValue<T>(selected, serializer, out var value))
            throw new JsonValueTypeException(GetErrorPath(path), typeof(T[]).Name, selected.Type.ToString());

        return value!;
    }

    /// <summary>
    /// Deserializes a JSON array at a dotted path as <typeparamref name="T"/>[] or returns a fallback for missing or null values.
    /// </summary>
    /// <exception cref="JsonValueTypeException">Thrown when the value exists but is not a JSON array or elements cannot be deserialized as <typeparamref name="T"/>.</exception>
    public static T[]? GetArrayOrDefault<T>(this JToken token, string path, T[]? defaultValue = null, JsonSerializer? serializer = null)
    {
        ArgumentNullException.ThrowIfNull(token);
        ArgumentNullException.ThrowIfNull(path);

        if (!JTokenPathNavigator.TrySelect(token, path, out var selected) || selected!.Type == JTokenType.Null)
            return defaultValue;

        if (selected.Type != JTokenType.Array)
            throw new JsonValueTypeException(GetErrorPath(path), "Array", selected.Type.ToString());

        if (!TryReadArrayValue<T>(selected, serializer, out var value))
            throw new JsonValueTypeException(GetErrorPath(path), typeof(T[]).Name, selected.Type.ToString());

        return value;
    }

    private static bool TryReadArrayValue<T>(JToken token, JsonSerializer? serializer, out T[]? value)
    {
        try
        {
            value = token.ToObject<T[]>(serializer ?? JsonSerializer.CreateDefault());
            return value is not null;
        }
        catch (JsonSerializationException)
        {
            value = null;
            return false;
        }
    }

    /// <summary>
    /// Attempts to read a nullable string value from a dotted JSON path.
    /// </summary>
    public static bool TryGetNullableString(this JToken token, string path, out string? value)
    {
        ArgumentNullException.ThrowIfNull(token);
        ArgumentNullException.ThrowIfNull(path);

        if (!JTokenPathNavigator.TrySelect(token, path, out var selected))
        {
            value = null;
            return false;
        }

        if (selected!.Type == JTokenType.Null)
        {
            value = null;
            return true;
        }

        return TryReadStringValue(selected, out value);
    }

    /// <summary>
    /// Reads a required nullable string value from a dotted JSON path.
    /// </summary>
    public static string? GetRequiredNullableString(this JToken token, string path)
    {
        ArgumentNullException.ThrowIfNull(token);
        ArgumentNullException.ThrowIfNull(path);

        if (!JTokenPathNavigator.TrySelect(token, path, out var selected))
        {
            throw new JsonPathNotFoundException(GetErrorPath(path));
        }

        if (selected!.Type == JTokenType.Null)
        {
            return null;
        }

        if (!TryReadStringValue(selected, out var value))
        {
            throw new JsonValueTypeException(GetErrorPath(path), "string", selected.Type.ToString());
        }

        return value;
    }

    /// <summary>
    /// Attempts to read a nullable boolean value from a dotted JSON path.
    /// </summary>
    public static bool TryGetNullableBoolean(this JToken token, string path, out bool? value) =>
        TryGetNullableCore(token, path, TryReadBooleanValue, out value);

    /// <summary>
    /// Reads a required nullable boolean value from a dotted JSON path.
    /// </summary>
    public static bool? GetRequiredNullableBoolean(this JToken token, string path) =>
        GetRequiredNullableCore<bool>(token, path, "boolean", TryReadBooleanValue);

    /// <summary>
    /// Attempts to read a nullable 32-bit integer value from a dotted JSON path.
    /// </summary>
    public static bool TryGetNullableInt32(this JToken token, string path, out int? value) =>
        TryGetNullableCore(token, path, TryReadInt32Value, out value);

    /// <summary>
    /// Reads a required nullable 32-bit integer value from a dotted JSON path.
    /// </summary>
    public static int? GetRequiredNullableInt32(this JToken token, string path) =>
        GetRequiredNullableCore<int>(token, path, "Int32", TryReadInt32Value);

    /// <summary>
    /// Attempts to read a nullable 64-bit integer value from a dotted JSON path.
    /// </summary>
    public static bool TryGetNullableInt64(this JToken token, string path, out long? value) =>
        TryGetNullableCore(token, path, TryReadInt64Value, out value);

    /// <summary>
    /// Reads a required nullable 64-bit integer value from a dotted JSON path.
    /// </summary>
    public static long? GetRequiredNullableInt64(this JToken token, string path) =>
        GetRequiredNullableCore<long>(token, path, "Int64", TryReadInt64Value);

    /// <summary>
    /// Attempts to read a nullable decimal value from a dotted JSON path.
    /// </summary>
    public static bool TryGetNullableDecimal(this JToken token, string path, out decimal? value) =>
        TryGetNullableCore(token, path, TryReadDecimalValue, out value);

    /// <summary>
    /// Reads a required nullable decimal value from a dotted JSON path.
    /// </summary>
    public static decimal? GetRequiredNullableDecimal(this JToken token, string path) =>
        GetRequiredNullableCore<decimal>(token, path, "Decimal", TryReadDecimalValue);

    /// <summary>
    /// Attempts to read a nullable double value from a dotted JSON path.
    /// </summary>
    public static bool TryGetNullableDouble(this JToken token, string path, out double? value) =>
        TryGetNullableCore(token, path, TryReadDoubleValue, out value);

    /// <summary>
    /// Reads a required nullable double value from a dotted JSON path.
    /// </summary>
    public static double? GetRequiredNullableDouble(this JToken token, string path) =>
        GetRequiredNullableCore<double>(token, path, "Double", TryReadDoubleValue);

    /// <summary>
    /// Attempts to read a nullable <see cref="Guid"/> value from a dotted JSON path.
    /// </summary>
    public static bool TryGetNullableGuid(this JToken token, string path, out Guid? value) =>
        TryGetNullableCore(token, path, TryReadGuidValue, out value);

    /// <summary>
    /// Reads a required nullable <see cref="Guid"/> value from a dotted JSON path.
    /// </summary>
    public static Guid? GetRequiredNullableGuid(this JToken token, string path) =>
        GetRequiredNullableCore<Guid>(token, path, "Guid", TryReadGuidValue);

    /// <summary>
    /// Attempts to read a nullable <see cref="DateTime"/> value from a dotted JSON path.
    /// </summary>
    public static bool TryGetNullableDateTime(this JToken token, string path, out DateTime? value) =>
        TryGetNullableCore(token, path, TryReadDateTimeValue, out value);

    /// <summary>
    /// Reads a required nullable <see cref="DateTime"/> value from a dotted JSON path.
    /// </summary>
    public static DateTime? GetRequiredNullableDateTime(this JToken token, string path) =>
        GetRequiredNullableCore<DateTime>(token, path, "DateTime", TryReadDateTimeValue);

    /// <summary>
    /// Attempts to read a nullable <see cref="DateTimeOffset"/> value from a dotted JSON path.
    /// </summary>
    public static bool TryGetNullableDateTimeOffset(this JToken token, string path, out DateTimeOffset? value) =>
        TryGetNullableCore(token, path, TryReadDateTimeOffsetValue, out value);

    /// <summary>
    /// Reads a required nullable <see cref="DateTimeOffset"/> value from a dotted JSON path.
    /// </summary>
    public static DateTimeOffset? GetRequiredNullableDateTimeOffset(this JToken token, string path) =>
        GetRequiredNullableCore<DateTimeOffset>(token, path, "DateTimeOffset", TryReadDateTimeOffsetValue);

    private static bool TryGetNullableCore<T>(JToken token, string path, TryReadValue<T> reader, out T? value)
        where T : struct
    {
        ArgumentNullException.ThrowIfNull(token);
        ArgumentNullException.ThrowIfNull(path);

        if (!JTokenPathNavigator.TrySelect(token, path, out var selected))
        {
            value = null;
            return false;
        }

        if (selected!.Type == JTokenType.Null)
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

    private static T? GetRequiredNullableCore<T>(JToken token, string path, string expectedType, TryReadValue<T> reader)
        where T : struct
    {
        ArgumentNullException.ThrowIfNull(token);
        ArgumentNullException.ThrowIfNull(path);

        if (!JTokenPathNavigator.TrySelect(token, path, out var selected))
        {
            throw new JsonPathNotFoundException(GetErrorPath(path));
        }

        if (selected!.Type == JTokenType.Null)
        {
            return null;
        }

        if (!reader(selected, out var value))
        {
            throw new JsonValueTypeException(GetErrorPath(path), expectedType, selected.Type.ToString());
        }

        return value;
    }

    private static bool TryGetCore<T>(JToken token, string path, TryReadValue<T> reader, out T value)
    {
        ArgumentNullException.ThrowIfNull(token);
        ArgumentNullException.ThrowIfNull(path);

        if (!JTokenPathNavigator.TrySelect(token, path, out var selected) || selected!.Type == JTokenType.Null)
        {
            value = default!;
            return false;
        }

        return reader(selected, out value);
    }

    private static bool TryGetCore<T, TState>(JToken token, string path, TryReadValue<T, TState> reader, out T value, TState state)
    {
        ArgumentNullException.ThrowIfNull(token);
        ArgumentNullException.ThrowIfNull(path);

        if (!JTokenPathNavigator.TrySelect(token, path, out var selected) || selected!.Type == JTokenType.Null)
        {
            value = default!;
            return false;
        }

        return reader(selected, out value, state);
    }

    private static T GetRequiredCore<T>(JToken token, string path, string expectedType, TryReadValue<T> reader)
    {
        ArgumentNullException.ThrowIfNull(token);
        ArgumentNullException.ThrowIfNull(path);

        if (!JTokenPathNavigator.TrySelect(token, path, out var selected))
        {
            throw new JsonPathNotFoundException(GetErrorPath(path));
        }

        if (selected!.Type == JTokenType.Null)
        {
            throw new JsonValueNullException(GetErrorPath(path));
        }

        if (!reader(selected, out var value))
        {
            throw new JsonValueTypeException(GetErrorPath(path), expectedType, selected.Type.ToString());
        }

        return value;
    }

    private static T GetRequiredCore<T, TState>(JToken token, string path, string expectedType, TryReadValue<T, TState> reader, TState state)
    {
        ArgumentNullException.ThrowIfNull(token);
        ArgumentNullException.ThrowIfNull(path);

        if (!JTokenPathNavigator.TrySelect(token, path, out var selected))
        {
            throw new JsonPathNotFoundException(GetErrorPath(path));
        }

        if (selected!.Type == JTokenType.Null)
        {
            throw new JsonValueNullException(GetErrorPath(path));
        }

        if (!reader(selected, out var value, state))
        {
            throw new JsonValueTypeException(GetErrorPath(path), expectedType, selected.Type.ToString());
        }

        return value;
    }

    private static T GetOrDefaultCore<T>(JToken token, string path, T defaultValue, string expectedType, TryReadValue<T> reader)
    {
        ArgumentNullException.ThrowIfNull(token);
        ArgumentNullException.ThrowIfNull(path);

        if (!JTokenPathNavigator.TrySelect(token, path, out var selected) || selected!.Type == JTokenType.Null)
        {
            return defaultValue;
        }

        if (!reader(selected, out var value))
        {
            throw new JsonValueTypeException(GetErrorPath(path), expectedType, selected.Type.ToString());
        }

        return value;
    }

    private static T GetOrDefaultCore<T, TState>(JToken token, string path, T defaultValue, string expectedType, TryReadValue<T, TState> reader, TState state)
    {
        ArgumentNullException.ThrowIfNull(token);
        ArgumentNullException.ThrowIfNull(path);

        if (!JTokenPathNavigator.TrySelect(token, path, out var selected) || selected!.Type == JTokenType.Null)
        {
            return defaultValue;
        }

        if (!reader(selected, out var value, state))
        {
            throw new JsonValueTypeException(GetErrorPath(path), expectedType, selected.Type.ToString());
        }

        return value;
    }

    private static bool TryReadStringValue(JToken token, out string? value)
    {
        if (token.Type == JTokenType.String)
        {
            value = token.Value<string>();
            return true;
        }

        value = default;
        return false;
    }

    private static bool TryReadBooleanValue(JToken token, out bool value)
    {
        if (token.Type == JTokenType.Boolean)
        {
            value = token.Value<bool>();
            return true;
        }

        value = default;
        return false;
    }

    private static bool TryReadInt32Value(JToken token, out int value)
    {
        if (token.Type == JTokenType.Integer)
        {
            try
            {
                value = token.Value<int>();
                return true;
            }
            catch (FormatException)
            {
            }
            catch (OverflowException)
            {
            }
            catch (InvalidCastException)
            {
            }
        }

        value = default;
        return false;
    }

    private static bool TryReadInt64Value(JToken token, out long value)
    {
        if (token.Type == JTokenType.Integer)
        {
            try
            {
                value = token.Value<long>();
                return true;
            }
            catch (FormatException)
            {
            }
            catch (OverflowException)
            {
            }
            catch (InvalidCastException)
            {
            }
        }

        value = default;
        return false;
    }

    private static bool TryReadDecimalValue(JToken token, out decimal value)
    {
        if (token.Type is JTokenType.Integer or JTokenType.Float)
        {
            try
            {
                value = token.Value<decimal>();
                return true;
            }
            catch (FormatException)
            {
            }
            catch (OverflowException)
            {
            }
            catch (InvalidCastException)
            {
            }
        }

        value = default;
        return false;
    }

    private static bool TryReadDoubleValue(JToken token, out double value)
    {
        if (token.Type is JTokenType.Integer or JTokenType.Float)
        {
            try
            {
                value = token.Value<double>();
                return true;
            }
            catch (FormatException)
            {
            }
            catch (OverflowException)
            {
            }
            catch (InvalidCastException)
            {
            }
        }

        value = default;
        return false;
    }

    private static bool TryReadGuidValue(JToken token, out Guid value)
    {
        if (token.Type == JTokenType.String)
        {
            return Guid.TryParse(token.Value<string>(), out value);
        }

        value = default;
        return false;
    }

    private static bool TryReadDateTimeValue(JToken token, out DateTime value)
    {
        if (token.Type == JTokenType.Date)
        {
            value = token.Value<DateTime>();
            return true;
        }

        if (token.Type == JTokenType.String)
        {
            return DateTime.TryParse(token.Value<string>(), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out value);
        }

        value = default;
        return false;
    }

    private static bool TryReadDateTimeOffsetValue(JToken token, out DateTimeOffset value)
    {
        if (token.Type == JTokenType.Date)
        {
            try
            {
                value = token.Value<DateTimeOffset>();
                return true;
            }
            catch (FormatException)
            {
            }
            catch (InvalidCastException)
            {
            }

            switch ((token as JValue)?.Value)
            {
                case DateTimeOffset dateTimeOffset:
                    value = dateTimeOffset;
                    return true;
                case DateTime dateTime:
                    value = new DateTimeOffset(dateTime);
                    return true;
            }
        }

        if (token.Type == JTokenType.String)
        {
            return DateTimeOffset.TryParse(token.Value<string>(), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out value);
        }

        value = default;
        return false;
    }

    private static bool TryReadObjectValue<T>(JToken token, JsonSerializer? serializer, out T value)
    {
        try
        {
            var deserialized = token.ToObject<T>(serializer ?? JsonSerializer.CreateDefault());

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
    }

    private static string GetErrorPath(string path) => path.Length == 0 ? "$" : path;

    private static string GetExpectedTypeName<T>() => typeof(T).FullName ?? typeof(T).Name;

    private delegate bool TryReadValue<T>(JToken token, out T value);

    private delegate bool TryReadValue<T, in TState>(JToken token, out T value, TState state);
}
