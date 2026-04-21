using System.Text.Json;

namespace StjTokenKit;

/// <summary>
/// Provides predictable path selection and typed read helpers for <see cref="JsonDocument"/>.
/// </summary>
public static partial class JsonDocumentExtensions
{
    /// <inheritdoc cref="JsonElementExtensions.TrySelect(JsonElement, string, out JsonElement)"/>
    public static bool TrySelect(this JsonDocument document, string path, out JsonElement value)
    {
        ArgumentNullException.ThrowIfNull(document);
        return document.RootElement.TrySelect(path, out value);
    }

    /// <inheritdoc cref="JsonElementExtensions.SelectRequired(JsonElement, string)"/>
    public static JsonElement SelectRequired(this JsonDocument document, string path)
    {
        ArgumentNullException.ThrowIfNull(document);
        return document.RootElement.SelectRequired(path);
    }

    /// <inheritdoc cref="JsonElementExtensions.Exists(JsonElement, string)"/>
    public static bool Exists(this JsonDocument document, string path)
    {
        ArgumentNullException.ThrowIfNull(document);
        return document.RootElement.Exists(path);
    }

    /// <inheritdoc cref="JsonElementExtensions.IsNull(JsonElement, string)"/>
    public static bool IsNull(this JsonDocument document, string path)
    {
        ArgumentNullException.ThrowIfNull(document);
        return document.RootElement.IsNull(path);
    }

    /// <inheritdoc cref="JsonElementExtensions.GetValueKind(JsonElement, string)"/>
    public static JsonValueKind? GetValueKind(this JsonDocument document, string path)
    {
        ArgumentNullException.ThrowIfNull(document);
        return document.RootElement.GetValueKind(path);
    }

    /// <inheritdoc cref="JsonElementExtensions.GetKind(JsonElement, string)"/>
    public static StjValueKind GetKind(this JsonDocument document, string path)
    {
        ArgumentNullException.ThrowIfNull(document);
        return document.RootElement.GetKind(path);
    }

    /// <inheritdoc cref="JsonElementExtensions.GetArrayLength(JsonElement, string)"/>
    public static int? GetArrayLength(this JsonDocument document, string path)
    {
        ArgumentNullException.ThrowIfNull(document);
        return document.RootElement.GetArrayLength(path);
    }

    /// <inheritdoc cref="JsonElementExtensions.TryGetArray{T}(JsonElement, string, out T[], JsonSerializerOptions?)"/>
    public static bool TryGetArray<T>(this JsonDocument document, string path, out T[]? value, JsonSerializerOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(document);
        return document.RootElement.TryGetArray(path, out value, options);
    }

    /// <inheritdoc cref="JsonElementExtensions.GetRequiredArray{T}(JsonElement, string, JsonSerializerOptions?)"/>
    public static T[] GetRequiredArray<T>(this JsonDocument document, string path, JsonSerializerOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(document);
        return document.RootElement.GetRequiredArray<T>(path, options);
    }

    /// <inheritdoc cref="JsonElementExtensions.GetArrayOrDefault{T}(JsonElement, string, T[], JsonSerializerOptions?)"/>
    public static T[]? GetArrayOrDefault<T>(this JsonDocument document, string path, T[]? defaultValue = null, JsonSerializerOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(document);
        return document.RootElement.GetArrayOrDefault(path, defaultValue, options);
    }

    /// <inheritdoc cref="JsonElementExtensions.TryGetNullableString(JsonElement, string, out string?)"/>
    public static bool TryGetNullableString(this JsonDocument document, string path, out string? value)
    {
        ArgumentNullException.ThrowIfNull(document);
        return document.RootElement.TryGetNullableString(path, out value);
    }

    /// <inheritdoc cref="JsonElementExtensions.GetRequiredNullableString(JsonElement, string)"/>
    public static string? GetRequiredNullableString(this JsonDocument document, string path)
    {
        ArgumentNullException.ThrowIfNull(document);
        return document.RootElement.GetRequiredNullableString(path);
    }

    /// <inheritdoc cref="JsonElementExtensions.TryGetNullableBoolean(JsonElement, string, out bool?)"/>
    public static bool TryGetNullableBoolean(this JsonDocument document, string path, out bool? value)
    {
        ArgumentNullException.ThrowIfNull(document);
        return document.RootElement.TryGetNullableBoolean(path, out value);
    }

    /// <inheritdoc cref="JsonElementExtensions.GetRequiredNullableBoolean(JsonElement, string)"/>
    public static bool? GetRequiredNullableBoolean(this JsonDocument document, string path)
    {
        ArgumentNullException.ThrowIfNull(document);
        return document.RootElement.GetRequiredNullableBoolean(path);
    }

    /// <inheritdoc cref="JsonElementExtensions.TryGetNullableInt32(JsonElement, string, out int?)"/>
    public static bool TryGetNullableInt32(this JsonDocument document, string path, out int? value)
    {
        ArgumentNullException.ThrowIfNull(document);
        return document.RootElement.TryGetNullableInt32(path, out value);
    }

    /// <inheritdoc cref="JsonElementExtensions.GetRequiredNullableInt32(JsonElement, string)"/>
    public static int? GetRequiredNullableInt32(this JsonDocument document, string path)
    {
        ArgumentNullException.ThrowIfNull(document);
        return document.RootElement.GetRequiredNullableInt32(path);
    }

    /// <inheritdoc cref="JsonElementExtensions.TryGetNullableInt64(JsonElement, string, out long?)"/>
    public static bool TryGetNullableInt64(this JsonDocument document, string path, out long? value)
    {
        ArgumentNullException.ThrowIfNull(document);
        return document.RootElement.TryGetNullableInt64(path, out value);
    }

    /// <inheritdoc cref="JsonElementExtensions.GetRequiredNullableInt64(JsonElement, string)"/>
    public static long? GetRequiredNullableInt64(this JsonDocument document, string path)
    {
        ArgumentNullException.ThrowIfNull(document);
        return document.RootElement.GetRequiredNullableInt64(path);
    }

    /// <inheritdoc cref="JsonElementExtensions.TryGetNullableDecimal(JsonElement, string, out decimal?)"/>
    public static bool TryGetNullableDecimal(this JsonDocument document, string path, out decimal? value)
    {
        ArgumentNullException.ThrowIfNull(document);
        return document.RootElement.TryGetNullableDecimal(path, out value);
    }

    /// <inheritdoc cref="JsonElementExtensions.GetRequiredNullableDecimal(JsonElement, string)"/>
    public static decimal? GetRequiredNullableDecimal(this JsonDocument document, string path)
    {
        ArgumentNullException.ThrowIfNull(document);
        return document.RootElement.GetRequiredNullableDecimal(path);
    }

    /// <inheritdoc cref="JsonElementExtensions.TryGetNullableDouble(JsonElement, string, out double?)"/>
    public static bool TryGetNullableDouble(this JsonDocument document, string path, out double? value)
    {
        ArgumentNullException.ThrowIfNull(document);
        return document.RootElement.TryGetNullableDouble(path, out value);
    }

    /// <inheritdoc cref="JsonElementExtensions.GetRequiredNullableDouble(JsonElement, string)"/>
    public static double? GetRequiredNullableDouble(this JsonDocument document, string path)
    {
        ArgumentNullException.ThrowIfNull(document);
        return document.RootElement.GetRequiredNullableDouble(path);
    }

    /// <inheritdoc cref="JsonElementExtensions.TryGetNullableGuid(JsonElement, string, out Guid?)"/>
    public static bool TryGetNullableGuid(this JsonDocument document, string path, out Guid? value)
    {
        ArgumentNullException.ThrowIfNull(document);
        return document.RootElement.TryGetNullableGuid(path, out value);
    }

    /// <inheritdoc cref="JsonElementExtensions.GetRequiredNullableGuid(JsonElement, string)"/>
    public static Guid? GetRequiredNullableGuid(this JsonDocument document, string path)
    {
        ArgumentNullException.ThrowIfNull(document);
        return document.RootElement.GetRequiredNullableGuid(path);
    }

    /// <inheritdoc cref="JsonElementExtensions.TryGetNullableDateTime(JsonElement, string, out DateTime?)"/>
    public static bool TryGetNullableDateTime(this JsonDocument document, string path, out DateTime? value)
    {
        ArgumentNullException.ThrowIfNull(document);
        return document.RootElement.TryGetNullableDateTime(path, out value);
    }

    /// <inheritdoc cref="JsonElementExtensions.GetRequiredNullableDateTime(JsonElement, string)"/>
    public static DateTime? GetRequiredNullableDateTime(this JsonDocument document, string path)
    {
        ArgumentNullException.ThrowIfNull(document);
        return document.RootElement.GetRequiredNullableDateTime(path);
    }

    /// <inheritdoc cref="JsonElementExtensions.TryGetNullableDateTimeOffset(JsonElement, string, out DateTimeOffset?)"/>
    public static bool TryGetNullableDateTimeOffset(this JsonDocument document, string path, out DateTimeOffset? value)
    {
        ArgumentNullException.ThrowIfNull(document);
        return document.RootElement.TryGetNullableDateTimeOffset(path, out value);
    }

    /// <inheritdoc cref="JsonElementExtensions.GetRequiredNullableDateTimeOffset(JsonElement, string)"/>
    public static DateTimeOffset? GetRequiredNullableDateTimeOffset(this JsonDocument document, string path)
    {
        ArgumentNullException.ThrowIfNull(document);
        return document.RootElement.GetRequiredNullableDateTimeOffset(path);
    }

    /// <inheritdoc cref="JsonElementExtensions.TryGetString(JsonElement, string, out string?)"/>
    public static bool TryGetString(this JsonDocument document, string path, out string? value)
    {
        ArgumentNullException.ThrowIfNull(document);
        return document.RootElement.TryGetString(path, out value);
    }

    /// <inheritdoc cref="JsonElementExtensions.GetRequiredString(JsonElement, string)"/>
    public static string GetRequiredString(this JsonDocument document, string path)
    {
        ArgumentNullException.ThrowIfNull(document);
        return document.RootElement.GetRequiredString(path);
    }

    /// <inheritdoc cref="JsonElementExtensions.GetStringOrDefault(JsonElement, string, string?)"/>
    public static string? GetStringOrDefault(this JsonDocument document, string path, string? defaultValue = default)
    {
        ArgumentNullException.ThrowIfNull(document);
        return document.RootElement.GetStringOrDefault(path, defaultValue);
    }

    /// <inheritdoc cref="JsonElementExtensions.TryGetBoolean(JsonElement, string, out bool)"/>
    public static bool TryGetBoolean(this JsonDocument document, string path, out bool value)
    {
        ArgumentNullException.ThrowIfNull(document);
        return document.RootElement.TryGetBoolean(path, out value);
    }

    /// <inheritdoc cref="JsonElementExtensions.GetRequiredBoolean(JsonElement, string)"/>
    public static bool GetRequiredBoolean(this JsonDocument document, string path)
    {
        ArgumentNullException.ThrowIfNull(document);
        return document.RootElement.GetRequiredBoolean(path);
    }

    /// <inheritdoc cref="JsonElementExtensions.GetBooleanOrDefault(JsonElement, string, bool)"/>
    public static bool GetBooleanOrDefault(this JsonDocument document, string path, bool defaultValue = default)
    {
        ArgumentNullException.ThrowIfNull(document);
        return document.RootElement.GetBooleanOrDefault(path, defaultValue);
    }

    /// <inheritdoc cref="JsonElementExtensions.TryGetInt32(JsonElement, string, out int)"/>
    public static bool TryGetInt32(this JsonDocument document, string path, out int value)
    {
        ArgumentNullException.ThrowIfNull(document);
        return document.RootElement.TryGetInt32(path, out value);
    }

    /// <inheritdoc cref="JsonElementExtensions.GetRequiredInt32(JsonElement, string)"/>
    public static int GetRequiredInt32(this JsonDocument document, string path)
    {
        ArgumentNullException.ThrowIfNull(document);
        return document.RootElement.GetRequiredInt32(path);
    }

    /// <inheritdoc cref="JsonElementExtensions.GetInt32OrDefault(JsonElement, string, int)"/>
    public static int GetInt32OrDefault(this JsonDocument document, string path, int defaultValue = default)
    {
        ArgumentNullException.ThrowIfNull(document);
        return document.RootElement.GetInt32OrDefault(path, defaultValue);
    }

    /// <inheritdoc cref="JsonElementExtensions.TryGetInt64(JsonElement, string, out long)"/>
    public static bool TryGetInt64(this JsonDocument document, string path, out long value)
    {
        ArgumentNullException.ThrowIfNull(document);
        return document.RootElement.TryGetInt64(path, out value);
    }

    /// <inheritdoc cref="JsonElementExtensions.GetRequiredInt64(JsonElement, string)"/>
    public static long GetRequiredInt64(this JsonDocument document, string path)
    {
        ArgumentNullException.ThrowIfNull(document);
        return document.RootElement.GetRequiredInt64(path);
    }

    /// <inheritdoc cref="JsonElementExtensions.GetInt64OrDefault(JsonElement, string, long)"/>
    public static long GetInt64OrDefault(this JsonDocument document, string path, long defaultValue = default)
    {
        ArgumentNullException.ThrowIfNull(document);
        return document.RootElement.GetInt64OrDefault(path, defaultValue);
    }

    /// <inheritdoc cref="JsonElementExtensions.TryGetDecimal(JsonElement, string, out decimal)"/>
    public static bool TryGetDecimal(this JsonDocument document, string path, out decimal value)
    {
        ArgumentNullException.ThrowIfNull(document);
        return document.RootElement.TryGetDecimal(path, out value);
    }

    /// <inheritdoc cref="JsonElementExtensions.GetRequiredDecimal(JsonElement, string)"/>
    public static decimal GetRequiredDecimal(this JsonDocument document, string path)
    {
        ArgumentNullException.ThrowIfNull(document);
        return document.RootElement.GetRequiredDecimal(path);
    }

    /// <inheritdoc cref="JsonElementExtensions.GetDecimalOrDefault(JsonElement, string, decimal)"/>
    public static decimal GetDecimalOrDefault(this JsonDocument document, string path, decimal defaultValue = default)
    {
        ArgumentNullException.ThrowIfNull(document);
        return document.RootElement.GetDecimalOrDefault(path, defaultValue);
    }

    /// <inheritdoc cref="JsonElementExtensions.TryGetDouble(JsonElement, string, out double)"/>
    public static bool TryGetDouble(this JsonDocument document, string path, out double value)
    {
        ArgumentNullException.ThrowIfNull(document);
        return document.RootElement.TryGetDouble(path, out value);
    }

    /// <inheritdoc cref="JsonElementExtensions.GetRequiredDouble(JsonElement, string)"/>
    public static double GetRequiredDouble(this JsonDocument document, string path)
    {
        ArgumentNullException.ThrowIfNull(document);
        return document.RootElement.GetRequiredDouble(path);
    }

    /// <inheritdoc cref="JsonElementExtensions.GetDoubleOrDefault(JsonElement, string, double)"/>
    public static double GetDoubleOrDefault(this JsonDocument document, string path, double defaultValue = default)
    {
        ArgumentNullException.ThrowIfNull(document);
        return document.RootElement.GetDoubleOrDefault(path, defaultValue);
    }

    /// <inheritdoc cref="JsonElementExtensions.TryGetGuid(JsonElement, string, out Guid)"/>
    public static bool TryGetGuid(this JsonDocument document, string path, out Guid value)
    {
        ArgumentNullException.ThrowIfNull(document);
        return document.RootElement.TryGetGuid(path, out value);
    }

    /// <inheritdoc cref="JsonElementExtensions.GetRequiredGuid(JsonElement, string)"/>
    public static Guid GetRequiredGuid(this JsonDocument document, string path)
    {
        ArgumentNullException.ThrowIfNull(document);
        return document.RootElement.GetRequiredGuid(path);
    }

    /// <inheritdoc cref="JsonElementExtensions.GetGuidOrDefault(JsonElement, string, Guid)"/>
    public static Guid GetGuidOrDefault(this JsonDocument document, string path, Guid defaultValue = default)
    {
        ArgumentNullException.ThrowIfNull(document);
        return document.RootElement.GetGuidOrDefault(path, defaultValue);
    }

    /// <inheritdoc cref="JsonElementExtensions.TryGetDateTime(JsonElement, string, out DateTime)"/>
    public static bool TryGetDateTime(this JsonDocument document, string path, out DateTime value)
    {
        ArgumentNullException.ThrowIfNull(document);
        return document.RootElement.TryGetDateTime(path, out value);
    }

    /// <inheritdoc cref="JsonElementExtensions.GetRequiredDateTime(JsonElement, string)"/>
    public static DateTime GetRequiredDateTime(this JsonDocument document, string path)
    {
        ArgumentNullException.ThrowIfNull(document);
        return document.RootElement.GetRequiredDateTime(path);
    }

    /// <inheritdoc cref="JsonElementExtensions.GetDateTimeOrDefault(JsonElement, string, DateTime)"/>
    public static DateTime GetDateTimeOrDefault(this JsonDocument document, string path, DateTime defaultValue = default)
    {
        ArgumentNullException.ThrowIfNull(document);
        return document.RootElement.GetDateTimeOrDefault(path, defaultValue);
    }

    /// <inheritdoc cref="JsonElementExtensions.TryGetDateTimeOffset(JsonElement, string, out DateTimeOffset)"/>
    public static bool TryGetDateTimeOffset(this JsonDocument document, string path, out DateTimeOffset value)
    {
        ArgumentNullException.ThrowIfNull(document);
        return document.RootElement.TryGetDateTimeOffset(path, out value);
    }

    /// <inheritdoc cref="JsonElementExtensions.GetRequiredDateTimeOffset(JsonElement, string)"/>
    public static DateTimeOffset GetRequiredDateTimeOffset(this JsonDocument document, string path)
    {
        ArgumentNullException.ThrowIfNull(document);
        return document.RootElement.GetRequiredDateTimeOffset(path);
    }

    /// <inheritdoc cref="JsonElementExtensions.GetDateTimeOffsetOrDefault(JsonElement, string, DateTimeOffset)"/>
    public static DateTimeOffset GetDateTimeOffsetOrDefault(this JsonDocument document, string path, DateTimeOffset defaultValue = default)
    {
        ArgumentNullException.ThrowIfNull(document);
        return document.RootElement.GetDateTimeOffsetOrDefault(path, defaultValue);
    }

    /// <inheritdoc cref="JsonElementExtensions.TryGetObject{T}(JsonElement, string, out T, JsonSerializerOptions?)"/>
    public static bool TryGetObject<T>(this JsonDocument document, string path, out T value, JsonSerializerOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(document);
        return document.RootElement.TryGetObject(path, out value, options);
    }

    /// <inheritdoc cref="JsonElementExtensions.GetRequiredObject{T}(JsonElement, string, JsonSerializerOptions?)"/>
    public static T GetRequiredObject<T>(this JsonDocument document, string path, JsonSerializerOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(document);
        return document.RootElement.GetRequiredObject<T>(path, options);
    }

    /// <inheritdoc cref="JsonElementExtensions.GetObjectOrDefault{T}(JsonElement, string, T, JsonSerializerOptions?)"/>
    public static T GetObjectOrDefault<T>(this JsonDocument document, string path, T defaultValue = default!, JsonSerializerOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(document);
        return document.RootElement.GetObjectOrDefault(path, defaultValue, options);
    }
}
