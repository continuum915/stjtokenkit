using System.Collections;
using System.Globalization;
using System.Text.Json;

namespace StjTokenKit;

/// <summary>
/// Provides predictable path selection and typed read helpers over CLR object graphs and dynamic values.
/// </summary>
public sealed class DynamicValueAccessor
{
    private readonly object? root;

    /// <summary>
    /// Initializes a new instance of the <see cref="DynamicValueAccessor"/> class.
    /// </summary>
    /// <param name="root">The root object or dynamic value to read from.</param>
    /// <param name="ignoreCase">When <see langword="true"/>, property and dictionary-key lookup ignores case.</param>
    public DynamicValueAccessor(object? root, bool ignoreCase = false)
    {
        this.root = root;
        IgnoreCase = ignoreCase;
    }

    /// <summary>
    /// Gets a value indicating whether property and dictionary-key lookup ignores case.
    /// </summary>
    public bool IgnoreCase { get; }

    /// <summary>
    /// Attempts to resolve a dotted path from the current root value.
    /// </summary>
    /// <param name="path">The path to resolve. An empty string selects the current root value.</param>
    /// <param name="value">The resolved value when the path exists.</param>
    /// <returns><see langword="true"/> when the path exists; otherwise, <see langword="false"/>.</returns>
    public bool TrySelect(string path, out object? value) =>
        DynamicPathNavigator.TrySelect(root, path, IgnoreCase, out value);

    /// <summary>
    /// Resolves a dotted path from the current root value or throws when the path does not exist.
    /// </summary>
    /// <param name="path">The path to resolve. An empty string selects the current root value.</param>
    /// <returns>The resolved value.</returns>
    /// <exception cref="JsonPathNotFoundException">Thrown when the path does not exist.</exception>
    public object? SelectRequired(string path)
    {
        if (!TrySelect(path, out var value))
        {
            throw new JsonPathNotFoundException(GetErrorPath(path));
        }

        return value;
    }

    /// <summary>
    /// Determines whether a dotted path exists from the current root value.
    /// </summary>
    public bool Exists(string path) =>
        TrySelect(path, out _);

    /// <summary>
    /// Determines whether a dotted path resolves to a null value.
    /// </summary>
    public bool IsNull(string path) =>
        TrySelect(path, out var value) && value is null;

    /// <summary>
    /// Gets the CLR type at a dotted path.
    /// </summary>
    /// <param name="path">The path to resolve.</param>
    /// <returns>The CLR type when a non-null value exists; otherwise, <see langword="null"/>.</returns>
    public Type? GetValueType(string path) =>
        TrySelect(path, out var value) ? value?.GetType() : null;

    /// <summary>
    /// Gets the <see cref="StjValueKind"/> at a dotted path.
    /// </summary>
    /// <param name="path">The path to resolve. An empty string selects the current root value.</param>
    /// <returns>The resolved <see cref="StjValueKind"/>.</returns>
    public StjValueKind GetKind(string path)
    {
        if (!TrySelect(path, out var value))
        {
            return StjValueKind.Missing;
        }

        if (value is null)
        {
            return StjValueKind.Null;
        }

        var type = value.GetType();

        if (type == typeof(string)) return StjValueKind.String;
        if (type == typeof(bool)) return StjValueKind.Boolean;

        if (IsNumericType(type)) return StjValueKind.Number;

        if (typeof(System.Collections.IDictionary).IsAssignableFrom(type)) return StjValueKind.Object;
        if (typeof(System.Collections.IEnumerable).IsAssignableFrom(type)) return StjValueKind.Array;

        return StjValueKind.Object;
    }

    private static bool IsNumericType(Type type)
    {
        return type == typeof(byte) || type == typeof(sbyte) ||
               type == typeof(short) || type == typeof(ushort) ||
               type == typeof(int) || type == typeof(uint) ||
               type == typeof(long) || type == typeof(ulong) ||
               type == typeof(float) || type == typeof(double) ||
               type == typeof(decimal);
    }

    /// <summary>
    /// Attempts to read a string value from a dotted path.
    /// </summary>
    public bool TryGetString(string path, out string? value) =>
        TryGetCore(path, TryReadStringValue, out value);

    /// <summary>
    /// Reads a required string value from a dotted path.
    /// </summary>
    public string GetRequiredString(string path) =>
        GetRequiredCore<string?>(path, "string", TryReadStringValue)!;

    /// <summary>
    /// Reads a string value from a dotted path or returns a fallback for missing or null values.
    /// </summary>
    public string? GetStringOrDefault(string path, string? defaultValue = default) =>
        GetOrDefaultCore(path, defaultValue, "string", TryReadStringValue);

    /// <summary>
    /// Attempts to read a boolean value from a dotted path.
    /// </summary>
    public bool TryGetBoolean(string path, out bool value) =>
        TryGetCore(path, TryReadBooleanValue, out value);

    /// <summary>
    /// Reads a required boolean value from a dotted path.
    /// </summary>
    public bool GetRequiredBoolean(string path) =>
        GetRequiredCore<bool>(path, "boolean", TryReadBooleanValue);

    /// <summary>
    /// Reads a boolean value from a dotted path or returns a fallback for missing or null values.
    /// </summary>
    public bool GetBooleanOrDefault(string path, bool defaultValue = default) =>
        GetOrDefaultCore(path, defaultValue, "boolean", TryReadBooleanValue);

    /// <summary>
    /// Attempts to read a 32-bit integer value from a dotted path.
    /// </summary>
    public bool TryGetInt32(string path, out int value) =>
        TryGetCore(path, TryReadInt32Value, out value);

    /// <summary>
    /// Reads a required 32-bit integer value from a dotted path.
    /// </summary>
    public int GetRequiredInt32(string path) =>
        GetRequiredCore<int>(path, "Int32", TryReadInt32Value);

    /// <summary>
    /// Reads a 32-bit integer value from a dotted path or returns a fallback for missing or null values.
    /// </summary>
    public int GetInt32OrDefault(string path, int defaultValue = default) =>
        GetOrDefaultCore(path, defaultValue, "Int32", TryReadInt32Value);

    /// <summary>
    /// Attempts to read a 64-bit integer value from a dotted path.
    /// </summary>
    public bool TryGetInt64(string path, out long value) =>
        TryGetCore(path, TryReadInt64Value, out value);

    /// <summary>
    /// Reads a required 64-bit integer value from a dotted path.
    /// </summary>
    public long GetRequiredInt64(string path) =>
        GetRequiredCore<long>(path, "Int64", TryReadInt64Value);

    /// <summary>
    /// Reads a 64-bit integer value from a dotted path or returns a fallback for missing or null values.
    /// </summary>
    public long GetInt64OrDefault(string path, long defaultValue = default) =>
        GetOrDefaultCore(path, defaultValue, "Int64", TryReadInt64Value);

    /// <summary>
    /// Attempts to read a decimal value from a dotted path.
    /// </summary>
    public bool TryGetDecimal(string path, out decimal value) =>
        TryGetCore(path, TryReadDecimalValue, out value);

    /// <summary>
    /// Reads a required decimal value from a dotted path.
    /// </summary>
    public decimal GetRequiredDecimal(string path) =>
        GetRequiredCore<decimal>(path, "Decimal", TryReadDecimalValue);

    /// <summary>
    /// Reads a decimal value from a dotted path or returns a fallback for missing or null values.
    /// </summary>
    public decimal GetDecimalOrDefault(string path, decimal defaultValue = default) =>
        GetOrDefaultCore(path, defaultValue, "Decimal", TryReadDecimalValue);

    /// <summary>
    /// Attempts to read a double value from a dotted path.
    /// </summary>
    public bool TryGetDouble(string path, out double value) =>
        TryGetCore(path, TryReadDoubleValue, out value);

    /// <summary>
    /// Reads a required double value from a dotted path.
    /// </summary>
    public double GetRequiredDouble(string path) =>
        GetRequiredCore<double>(path, "Double", TryReadDoubleValue);

    /// <summary>
    /// Reads a double value from a dotted path or returns a fallback for missing or null values.
    /// </summary>
    public double GetDoubleOrDefault(string path, double defaultValue = default) =>
        GetOrDefaultCore(path, defaultValue, "Double", TryReadDoubleValue);

    /// <summary>
    /// Attempts to read a <see cref="Guid"/> value from a dotted path.
    /// </summary>
    public bool TryGetGuid(string path, out Guid value) =>
        TryGetCore(path, TryReadGuidValue, out value);

    /// <summary>
    /// Reads a required <see cref="Guid"/> value from a dotted path.
    /// </summary>
    public Guid GetRequiredGuid(string path) =>
        GetRequiredCore<Guid>(path, "Guid", TryReadGuidValue);

    /// <summary>
    /// Reads a <see cref="Guid"/> value from a dotted path or returns a fallback for missing or null values.
    /// </summary>
    public Guid GetGuidOrDefault(string path, Guid defaultValue = default) =>
        GetOrDefaultCore(path, defaultValue, "Guid", TryReadGuidValue);

    /// <summary>
    /// Attempts to read a <see cref="DateTime"/> value from a dotted path.
    /// </summary>
    public bool TryGetDateTime(string path, out DateTime value) =>
        TryGetCore(path, TryReadDateTimeValue, out value);

    /// <summary>
    /// Reads a required <see cref="DateTime"/> value from a dotted path.
    /// </summary>
    public DateTime GetRequiredDateTime(string path) =>
        GetRequiredCore<DateTime>(path, "DateTime", TryReadDateTimeValue);

    /// <summary>
    /// Reads a <see cref="DateTime"/> value from a dotted path or returns a fallback for missing or null values.
    /// </summary>
    public DateTime GetDateTimeOrDefault(string path, DateTime defaultValue = default) =>
        GetOrDefaultCore(path, defaultValue, "DateTime", TryReadDateTimeValue);

    /// <summary>
    /// Attempts to read a <see cref="DateTimeOffset"/> value from a dotted path.
    /// </summary>
    public bool TryGetDateTimeOffset(string path, out DateTimeOffset value) =>
        TryGetCore(path, TryReadDateTimeOffsetValue, out value);

    /// <summary>
    /// Reads a required <see cref="DateTimeOffset"/> value from a dotted path.
    /// </summary>
    public DateTimeOffset GetRequiredDateTimeOffset(string path) =>
        GetRequiredCore<DateTimeOffset>(path, "DateTimeOffset", TryReadDateTimeOffsetValue);

    /// <summary>
    /// Reads a <see cref="DateTimeOffset"/> value from a dotted path or returns a fallback for missing or null values.
    /// </summary>
    public DateTimeOffset GetDateTimeOffsetOrDefault(string path, DateTimeOffset defaultValue = default) =>
        GetOrDefaultCore(path, defaultValue, "DateTimeOffset", TryReadDateTimeOffsetValue);

    /// <summary>
    /// Attempts to read an object value from a dotted path.
    /// </summary>
    public bool TryGetObject<T>(string path, out T value, JsonSerializerOptions? options = null) =>
        TryGetCore(path, static (object selected, out T result, JsonSerializerOptions? serializerOptions) => TryReadObjectValue(selected, serializerOptions, out result), out value, options);

    /// <summary>
    /// Reads a required object value from a dotted path.
    /// </summary>
    public T GetRequiredObject<T>(string path, JsonSerializerOptions? options = null) =>
        GetRequiredCore(path, GetExpectedTypeName<T>(), static (object selected, out T result, JsonSerializerOptions? serializerOptions) => TryReadObjectValue(selected, serializerOptions, out result), options);

    /// <summary>
    /// Reads an object value from a dotted path or returns a fallback for missing or null values.
    /// </summary>
    public T GetObjectOrDefault<T>(string path, T defaultValue = default!, JsonSerializerOptions? options = null) =>
        GetOrDefaultCore(path, defaultValue, GetExpectedTypeName<T>(), static (object selected, out T result, JsonSerializerOptions? serializerOptions) => TryReadObjectValue(selected, serializerOptions, out result), options);

    /// <summary>
    /// Gets the number of elements in a collection at a dotted path.
    /// </summary>
    /// <returns>The element count, or <see langword="null"/> when the path does not exist, is null, or is not a collection.</returns>
    public int? GetArrayLength(string path)
    {
        if (!TrySelect(path, out var selected) || selected is null || selected is string)
            return null;

        if (selected is IList list) return list.Count;
        if (selected is ICollection collection) return collection.Count;

        var readOnlyCollType = selected.GetType().GetInterfaces()
            .FirstOrDefault(static i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IReadOnlyCollection<>));

        if (readOnlyCollType is not null)
            return (int)readOnlyCollType.GetProperty("Count")!.GetValue(selected)!;

        return null;
    }

    /// <summary>
    /// Attempts to read a collection at a dotted path as <typeparamref name="T"/>[].
    /// </summary>
    /// <returns><see langword="true"/> when the path exists, is not null, is a collection, and all elements can be read as <typeparamref name="T"/>.</returns>
    public bool TryGetArray<T>(string path, out T[]? value, JsonSerializerOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(path);

        if (!TrySelect(path, out var selected) || selected is null)
        {
            value = null;
            return false;
        }

        if (selected is string || selected is not IEnumerable)
        {
            value = null;
            return false;
        }

        return TryReadObjectValue<T[]>(selected, options, out value);
    }

    /// <summary>
    /// Reads a required collection at a dotted path as <typeparamref name="T"/>[].
    /// </summary>
    /// <exception cref="JsonPathNotFoundException">Thrown when the path does not exist.</exception>
    /// <exception cref="JsonValueNullException">Thrown when the path resolves to <c>null</c>.</exception>
    /// <exception cref="JsonValueTypeException">Thrown when the value is not a collection or elements cannot be read as <typeparamref name="T"/>.</exception>
    public T[] GetRequiredArray<T>(string path, JsonSerializerOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(path);

        if (!TrySelect(path, out var selected))
            throw new JsonPathNotFoundException(GetErrorPath(path));

        if (selected is null)
            throw new JsonValueNullException(GetErrorPath(path));

        if (selected is string || selected is not IEnumerable)
            throw new JsonValueTypeException(GetErrorPath(path), "Array", selected.GetType().FullName ?? selected.GetType().Name);

        if (!TryReadObjectValue<T[]>(selected, options, out var value))
            throw new JsonValueTypeException(GetErrorPath(path), typeof(T[]).Name, selected.GetType().FullName ?? selected.GetType().Name);

        return value!;
    }

    /// <summary>
    /// Reads a collection at a dotted path as <typeparamref name="T"/>[] or returns a fallback for missing or null values.
    /// </summary>
    /// <exception cref="JsonValueTypeException">Thrown when the value exists but is not a collection or elements cannot be read as <typeparamref name="T"/>.</exception>
    public T[]? GetArrayOrDefault<T>(string path, T[]? defaultValue = null, JsonSerializerOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(path);

        if (!TrySelect(path, out var selected) || selected is null)
            return defaultValue;

        if (selected is string || selected is not IEnumerable)
            throw new JsonValueTypeException(GetErrorPath(path), "Array", selected.GetType().FullName ?? selected.GetType().Name);

        if (!TryReadObjectValue<T[]>(selected, options, out var value))
            throw new JsonValueTypeException(GetErrorPath(path), typeof(T[]).Name, selected.GetType().FullName ?? selected.GetType().Name);

        return value;
    }

    /// <summary>
    /// Attempts to read a nullable string value from a dotted path.
    /// </summary>
    public bool TryGetNullableString(string path, out string? value)
    {
        ArgumentNullException.ThrowIfNull(path);

        if (!TrySelect(path, out var selected))
        {
            value = null;
            return false;
        }

        if (selected is null)
        {
            value = null;
            return true;
        }

        return TryReadStringValue(selected, out value);
    }

    /// <summary>
    /// Reads a required nullable string value from a dotted path.
    /// </summary>
    public string? GetRequiredNullableString(string path)
    {
        ArgumentNullException.ThrowIfNull(path);

        if (!TrySelect(path, out var selected))
        {
            throw new JsonPathNotFoundException(GetErrorPath(path));
        }

        if (selected is null)
        {
            return null;
        }

        if (!TryReadStringValue(selected, out var value))
        {
            throw new JsonValueTypeException(GetErrorPath(path), "string", selected.GetType().FullName ?? selected.GetType().Name);
        }

        return value;
    }

    /// <summary>
    /// Attempts to read a nullable boolean value from a dotted path.
    /// </summary>
    public bool TryGetNullableBoolean(string path, out bool? value) =>
        TryGetNullableCore(path, TryReadBooleanValue, out value);

    /// <summary>
    /// Reads a required nullable boolean value from a dotted path.
    /// </summary>
    public bool? GetRequiredNullableBoolean(string path) =>
        GetRequiredNullableCore<bool>(path, "boolean", TryReadBooleanValue);

    /// <summary>
    /// Attempts to read a nullable 32-bit integer value from a dotted path.
    /// </summary>
    public bool TryGetNullableInt32(string path, out int? value) =>
        TryGetNullableCore(path, TryReadInt32Value, out value);

    /// <summary>
    /// Reads a required nullable 32-bit integer value from a dotted path.
    /// </summary>
    public int? GetRequiredNullableInt32(string path) =>
        GetRequiredNullableCore<int>(path, "Int32", TryReadInt32Value);

    /// <summary>
    /// Attempts to read a nullable 64-bit integer value from a dotted path.
    /// </summary>
    public bool TryGetNullableInt64(string path, out long? value) =>
        TryGetNullableCore(path, TryReadInt64Value, out value);

    /// <summary>
    /// Reads a required nullable 64-bit integer value from a dotted path.
    /// </summary>
    public long? GetRequiredNullableInt64(string path) =>
        GetRequiredNullableCore<long>(path, "Int64", TryReadInt64Value);

    /// <summary>
    /// Attempts to read a nullable decimal value from a dotted path.
    /// </summary>
    public bool TryGetNullableDecimal(string path, out decimal? value) =>
        TryGetNullableCore(path, TryReadDecimalValue, out value);

    /// <summary>
    /// Reads a required nullable decimal value from a dotted path.
    /// </summary>
    public decimal? GetRequiredNullableDecimal(string path) =>
        GetRequiredNullableCore<decimal>(path, "Decimal", TryReadDecimalValue);

    /// <summary>
    /// Attempts to read a nullable double value from a dotted path.
    /// </summary>
    public bool TryGetNullableDouble(string path, out double? value) =>
        TryGetNullableCore(path, TryReadDoubleValue, out value);

    /// <summary>
    /// Reads a required nullable double value from a dotted path.
    /// </summary>
    public double? GetRequiredNullableDouble(string path) =>
        GetRequiredNullableCore<double>(path, "Double", TryReadDoubleValue);

    /// <summary>
    /// Attempts to read a nullable <see cref="Guid"/> value from a dotted path.
    /// </summary>
    public bool TryGetNullableGuid(string path, out Guid? value) =>
        TryGetNullableCore(path, TryReadGuidValue, out value);

    /// <summary>
    /// Reads a required nullable <see cref="Guid"/> value from a dotted path.
    /// </summary>
    public Guid? GetRequiredNullableGuid(string path) =>
        GetRequiredNullableCore<Guid>(path, "Guid", TryReadGuidValue);

    /// <summary>
    /// Attempts to read a nullable <see cref="DateTime"/> value from a dotted path.
    /// </summary>
    public bool TryGetNullableDateTime(string path, out DateTime? value) =>
        TryGetNullableCore(path, TryReadDateTimeValue, out value);

    /// <summary>
    /// Reads a required nullable <see cref="DateTime"/> value from a dotted path.
    /// </summary>
    public DateTime? GetRequiredNullableDateTime(string path) =>
        GetRequiredNullableCore<DateTime>(path, "DateTime", TryReadDateTimeValue);

    /// <summary>
    /// Attempts to read a nullable <see cref="DateTimeOffset"/> value from a dotted path.
    /// </summary>
    public bool TryGetNullableDateTimeOffset(string path, out DateTimeOffset? value) =>
        TryGetNullableCore(path, TryReadDateTimeOffsetValue, out value);

    /// <summary>
    /// Reads a required nullable <see cref="DateTimeOffset"/> value from a dotted path.
    /// </summary>
    public DateTimeOffset? GetRequiredNullableDateTimeOffset(string path) =>
        GetRequiredNullableCore<DateTimeOffset>(path, "DateTimeOffset", TryReadDateTimeOffsetValue);

    private bool TryGetNullableCore<T>(string path, TryReadValue<T> reader, out T? value)
        where T : struct
    {
        ArgumentNullException.ThrowIfNull(path);

        if (!TrySelect(path, out var selected))
        {
            value = null;
            return false;
        }

        if (selected is null)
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

    private T? GetRequiredNullableCore<T>(string path, string expectedType, TryReadValue<T> reader)
        where T : struct
    {
        ArgumentNullException.ThrowIfNull(path);

        if (!TrySelect(path, out var selected))
        {
            throw new JsonPathNotFoundException(GetErrorPath(path));
        }

        if (selected is null)
        {
            return null;
        }

        if (!reader(selected, out var value))
        {
            throw new JsonValueTypeException(GetErrorPath(path), expectedType, selected.GetType().FullName ?? selected.GetType().Name);
        }

        return value;
    }

    private bool TryGetCore<T>(string path, TryReadValue<T> reader, out T value)
    {
        ArgumentNullException.ThrowIfNull(path);

        if (!TrySelect(path, out var selected) || selected is null)
        {
            value = default!;
            return false;
        }

        return reader(selected, out value);
    }

    private bool TryGetCore<T, TState>(string path, TryReadValue<T, TState> reader, out T value, TState state)
    {
        ArgumentNullException.ThrowIfNull(path);

        if (!TrySelect(path, out var selected) || selected is null)
        {
            value = default!;
            return false;
        }

        return reader(selected, out value, state);
    }

    private T GetRequiredCore<T>(string path, string expectedType, TryReadValue<T> reader)
    {
        ArgumentNullException.ThrowIfNull(path);

        if (!TrySelect(path, out var selected))
        {
            throw new JsonPathNotFoundException(GetErrorPath(path));
        }

        if (selected is null)
        {
            throw new JsonValueNullException(GetErrorPath(path));
        }

        if (!reader(selected, out var value))
        {
            throw new JsonValueTypeException(GetErrorPath(path), expectedType, selected.GetType().FullName ?? selected.GetType().Name);
        }

        return value;
    }

    private T GetRequiredCore<T, TState>(string path, string expectedType, TryReadValue<T, TState> reader, TState state)
    {
        ArgumentNullException.ThrowIfNull(path);

        if (!TrySelect(path, out var selected))
        {
            throw new JsonPathNotFoundException(GetErrorPath(path));
        }

        if (selected is null)
        {
            throw new JsonValueNullException(GetErrorPath(path));
        }

        if (!reader(selected, out var value, state))
        {
            throw new JsonValueTypeException(GetErrorPath(path), expectedType, selected.GetType().FullName ?? selected.GetType().Name);
        }

        return value;
    }

    private T GetOrDefaultCore<T>(string path, T defaultValue, string expectedType, TryReadValue<T> reader)
    {
        ArgumentNullException.ThrowIfNull(path);

        if (!TrySelect(path, out var selected) || selected is null)
        {
            return defaultValue;
        }

        if (!reader(selected, out var value))
        {
            throw new JsonValueTypeException(GetErrorPath(path), expectedType, selected.GetType().FullName ?? selected.GetType().Name);
        }

        return value;
    }

    private T GetOrDefaultCore<T, TState>(string path, T defaultValue, string expectedType, TryReadValue<T, TState> reader, TState state)
    {
        ArgumentNullException.ThrowIfNull(path);

        if (!TrySelect(path, out var selected) || selected is null)
        {
            return defaultValue;
        }

        if (!reader(selected, out var value, state))
        {
            throw new JsonValueTypeException(GetErrorPath(path), expectedType, selected.GetType().FullName ?? selected.GetType().Name);
        }

        return value;
    }

    private static bool TryReadStringValue(object value, out string? result)
    {
        if (value is string stringValue)
        {
            result = stringValue;
            return true;
        }

        result = default;
        return false;
    }

    private static bool TryReadBooleanValue(object value, out bool result)
    {
        if (value is bool boolValue)
        {
            result = boolValue;
            return true;
        }

        result = default;
        return false;
    }

    private static bool TryReadInt32Value(object value, out int result)
    {
        switch (value)
        {
            case int intValue:
                result = intValue;
                return true;
            case sbyte sbyteValue:
                result = sbyteValue;
                return true;
            case byte byteValue:
                result = byteValue;
                return true;
            case short shortValue:
                result = shortValue;
                return true;
            case ushort ushortValue:
                result = ushortValue;
                return true;
            case uint uintValue when uintValue <= int.MaxValue:
                result = (int)uintValue;
                return true;
            case long longValue when longValue is >= int.MinValue and <= int.MaxValue:
                result = (int)longValue;
                return true;
            case ulong ulongValue when ulongValue <= int.MaxValue:
                result = (int)ulongValue;
                return true;
            case decimal decimalValue when decimal.Truncate(decimalValue) == decimalValue && decimalValue is >= int.MinValue and <= int.MaxValue:
                result = (int)decimalValue;
                return true;
            case double doubleValue when double.IsFinite(doubleValue) && double.Truncate(doubleValue) == doubleValue && doubleValue is >= int.MinValue and <= int.MaxValue:
                result = (int)doubleValue;
                return true;
            case float floatValue when float.IsFinite(floatValue) && float.Truncate(floatValue) == floatValue && floatValue is >= int.MinValue and <= int.MaxValue:
                result = (int)floatValue;
                return true;
            default:
                result = default;
                return false;
        }
    }

    private static bool TryReadInt64Value(object value, out long result)
    {
        switch (value)
        {
            case long longValue:
                result = longValue;
                return true;
            case int intValue:
                result = intValue;
                return true;
            case sbyte sbyteValue:
                result = sbyteValue;
                return true;
            case byte byteValue:
                result = byteValue;
                return true;
            case short shortValue:
                result = shortValue;
                return true;
            case ushort ushortValue:
                result = ushortValue;
                return true;
            case uint uintValue:
                result = uintValue;
                return true;
            case ulong ulongValue when ulongValue <= long.MaxValue:
                result = (long)ulongValue;
                return true;
            case decimal decimalValue when decimal.Truncate(decimalValue) == decimalValue && decimalValue is >= long.MinValue and <= long.MaxValue:
                result = (long)decimalValue;
                return true;
            case double doubleValue when double.IsFinite(doubleValue) && double.Truncate(doubleValue) == doubleValue && doubleValue is >= long.MinValue and <= long.MaxValue:
                result = (long)doubleValue;
                return true;
            case float floatValue when float.IsFinite(floatValue) && float.Truncate(floatValue) == floatValue && floatValue is >= long.MinValue and <= long.MaxValue:
                result = (long)floatValue;
                return true;
            default:
                result = default;
                return false;
        }
    }

    private static bool TryReadDecimalValue(object value, out decimal result)
    {
        switch (value)
        {
            case decimal decimalValue:
                result = decimalValue;
                return true;
            case int intValue:
                result = intValue;
                return true;
            case long longValue:
                result = longValue;
                return true;
            case sbyte sbyteValue:
                result = sbyteValue;
                return true;
            case byte byteValue:
                result = byteValue;
                return true;
            case short shortValue:
                result = shortValue;
                return true;
            case ushort ushortValue:
                result = ushortValue;
                return true;
            case uint uintValue:
                result = uintValue;
                return true;
            case ulong ulongValue:
                result = ulongValue;
                return true;
            case float floatValue when float.IsFinite(floatValue):
                result = (decimal)floatValue;
                return true;
            case double doubleValue when double.IsFinite(doubleValue):
                result = (decimal)doubleValue;
                return true;
            default:
                result = default;
                return false;
        }
    }

    private static bool TryReadDoubleValue(object value, out double result)
    {
        switch (value)
        {
            case double doubleValue:
                result = doubleValue;
                return true;
            case float floatValue:
                result = floatValue;
                return true;
            case decimal decimalValue:
                result = (double)decimalValue;
                return true;
            case int intValue:
                result = intValue;
                return true;
            case long longValue:
                result = longValue;
                return true;
            case sbyte sbyteValue:
                result = sbyteValue;
                return true;
            case byte byteValue:
                result = byteValue;
                return true;
            case short shortValue:
                result = shortValue;
                return true;
            case ushort ushortValue:
                result = ushortValue;
                return true;
            case uint uintValue:
                result = uintValue;
                return true;
            case ulong ulongValue:
                result = ulongValue;
                return true;
            default:
                result = default;
                return false;
        }
    }

    private static bool TryReadGuidValue(object value, out Guid result)
    {
        switch (value)
        {
            case Guid guidValue:
                result = guidValue;
                return true;
            case string stringValue:
                return Guid.TryParse(stringValue, out result);
            default:
                result = default;
                return false;
        }
    }

    private static bool TryReadDateTimeValue(object value, out DateTime result)
    {
        switch (value)
        {
            case DateTime dateTimeValue:
                result = dateTimeValue;
                return true;
            case DateTimeOffset dateTimeOffsetValue:
                result = dateTimeOffsetValue.DateTime;
                return true;
            case string stringValue:
                return DateTime.TryParse(stringValue, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out result);
            default:
                result = default;
                return false;
        }
    }

    private static bool TryReadDateTimeOffsetValue(object value, out DateTimeOffset result)
    {
        switch (value)
        {
            case DateTimeOffset dateTimeOffsetValue:
                result = dateTimeOffsetValue;
                return true;
            case DateTime dateTimeValue:
                result = new DateTimeOffset(dateTimeValue);
                return true;
            case string stringValue:
                return DateTimeOffset.TryParse(stringValue, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out result);
            default:
                result = default;
                return false;
        }
    }

    private static bool TryReadObjectValue<T>(object value, JsonSerializerOptions? options, out T result)
    {
        if (value is T typedValue)
        {
            result = typedValue;
            return true;
        }

        try
        {
            var json = JsonSerializer.Serialize(value, options);
            var deserialized = JsonSerializer.Deserialize<T>(json, options);

            if (deserialized is null)
            {
                result = default!;
                return false;
            }

            result = deserialized;
            return true;
        }
        catch (JsonException)
        {
            result = default!;
            return false;
        }
        catch (NotSupportedException)
        {
            result = default!;
            return false;
        }
    }

    private static string GetErrorPath(string path) => path.Length == 0 ? "$" : path;

    private static string GetExpectedTypeName<T>() => typeof(T).FullName ?? typeof(T).Name;

    private delegate bool TryReadValue<T>(object value, out T result);

    private delegate bool TryReadValue<T, in TState>(object value, out T result, TState state);
}
