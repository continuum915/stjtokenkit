using System.Text.Json;
using Newtonsoft.Json.Linq;
using StjTokenKit;

namespace StjTokenKit.Tests;

public class NullableReaderTests
{
    private const string Json = """
        {
            "str": "hello",
            "bool": true,
            "int32": 2147483647,
            "int64": 9223372036854775807,
            "decimal": 1.5,
            "double": 3.14,
            "guid": "f9c265be-f4a2-4140-ad95-9ed57cd6ef09",
            "dt": "2024-01-15T10:30:00",
            "dto": "2024-01-15T10:30:00+05:00",
            "nil": null
        }
        """;

    // ── JsonElement ───────────────────────────────────────────────────────────

    [Fact]
    public void JsonElement_TryGetNullableString_covers_all_states()
    {
        using var doc = JsonDocument.Parse(Json);

        Assert.True(doc.TryGetNullableString("str", out var val));
        Assert.Equal("hello", val);

        Assert.True(doc.TryGetNullableString("nil", out val));
        Assert.Null(val);

        Assert.False(doc.TryGetNullableString("missing", out _));
        Assert.False(doc.TryGetNullableString("bool", out _));
    }

    [Fact]
    public void JsonElement_GetRequiredNullableString_covers_all_states()
    {
        using var doc = JsonDocument.Parse(Json);

        Assert.Equal("hello", doc.GetRequiredNullableString("str"));
        Assert.Null(doc.GetRequiredNullableString("nil"));
        Assert.Throws<JsonPathNotFoundException>(() => doc.GetRequiredNullableString("missing"));
        Assert.Throws<JsonValueTypeException>(() => doc.GetRequiredNullableString("bool"));
    }

    [Fact]
    public void JsonElement_nullable_readers_cover_all_types()
    {
        using var doc = JsonDocument.Parse(Json);

        Assert.True(doc.TryGetNullableBoolean("bool", out var b)); Assert.True(b);
        Assert.True(doc.TryGetNullableBoolean("nil", out b)); Assert.Null(b);
        Assert.False(doc.TryGetNullableBoolean("missing", out _));
        Assert.False(doc.TryGetNullableBoolean("str", out _));
        Assert.Null(doc.GetRequiredNullableBoolean("nil"));
        Assert.Throws<JsonPathNotFoundException>(() => doc.GetRequiredNullableBoolean("missing"));
        Assert.Throws<JsonValueTypeException>(() => doc.GetRequiredNullableBoolean("str"));

        Assert.True(doc.TryGetNullableInt32("int32", out var i32)); Assert.Equal(int.MaxValue, i32);
        Assert.True(doc.TryGetNullableInt32("nil", out i32)); Assert.Null(i32);
        Assert.False(doc.TryGetNullableInt32("missing", out _));
        Assert.False(doc.TryGetNullableInt32("str", out _));
        Assert.Null(doc.GetRequiredNullableInt32("nil"));
        Assert.Throws<JsonPathNotFoundException>(() => doc.GetRequiredNullableInt32("missing"));
        Assert.Throws<JsonValueTypeException>(() => doc.GetRequiredNullableInt32("str"));

        Assert.True(doc.TryGetNullableInt64("int64", out var i64)); Assert.Equal(long.MaxValue, i64);
        Assert.True(doc.TryGetNullableInt64("nil", out i64)); Assert.Null(i64);
        Assert.Null(doc.GetRequiredNullableInt64("nil"));
        Assert.Throws<JsonPathNotFoundException>(() => doc.GetRequiredNullableInt64("missing"));

        Assert.True(doc.TryGetNullableDecimal("decimal", out var dec)); Assert.Equal(1.5m, dec);
        Assert.True(doc.TryGetNullableDecimal("nil", out dec)); Assert.Null(dec);
        Assert.Null(doc.GetRequiredNullableDecimal("nil"));
        Assert.Throws<JsonPathNotFoundException>(() => doc.GetRequiredNullableDecimal("missing"));

        Assert.True(doc.TryGetNullableDouble("double", out var dbl)); Assert.Equal(3.14, dbl);
        Assert.True(doc.TryGetNullableDouble("nil", out dbl)); Assert.Null(dbl);
        Assert.Null(doc.GetRequiredNullableDouble("nil"));
        Assert.Throws<JsonPathNotFoundException>(() => doc.GetRequiredNullableDouble("missing"));

        Assert.True(doc.TryGetNullableGuid("guid", out var g));
        Assert.Equal(Guid.Parse("f9c265be-f4a2-4140-ad95-9ed57cd6ef09"), g);
        Assert.True(doc.TryGetNullableGuid("nil", out g)); Assert.Null(g);
        Assert.Null(doc.GetRequiredNullableGuid("nil"));
        Assert.Throws<JsonPathNotFoundException>(() => doc.GetRequiredNullableGuid("missing"));

        Assert.True(doc.TryGetNullableDateTime("dt", out var dt));
        Assert.Equal(new DateTime(2024, 1, 15, 10, 30, 0), dt);
        Assert.True(doc.TryGetNullableDateTime("nil", out dt)); Assert.Null(dt);
        Assert.Null(doc.GetRequiredNullableDateTime("nil"));
        Assert.Throws<JsonPathNotFoundException>(() => doc.GetRequiredNullableDateTime("missing"));

        Assert.True(doc.TryGetNullableDateTimeOffset("dto", out var dto));
        Assert.Equal(new DateTimeOffset(2024, 1, 15, 10, 30, 0, TimeSpan.FromHours(5)), dto);
        Assert.True(doc.TryGetNullableDateTimeOffset("nil", out dto)); Assert.Null(dto);
        Assert.Null(doc.GetRequiredNullableDateTimeOffset("nil"));
        Assert.Throws<JsonPathNotFoundException>(() => doc.GetRequiredNullableDateTimeOffset("missing"));
    }

    // ── JToken ────────────────────────────────────────────────────────────────

    [Fact]
    public void JToken_TryGetNullableString_covers_all_states()
    {
        var token = JToken.Parse(Json);

        Assert.True(token.TryGetNullableString("str", out var val));
        Assert.Equal("hello", val);

        Assert.True(token.TryGetNullableString("nil", out val));
        Assert.Null(val);

        Assert.False(token.TryGetNullableString("missing", out _));
        Assert.False(token.TryGetNullableString("bool", out _));
    }

    [Fact]
    public void JToken_GetRequiredNullableString_covers_all_states()
    {
        var token = JToken.Parse(Json);

        Assert.Equal("hello", token.GetRequiredNullableString("str"));
        Assert.Null(token.GetRequiredNullableString("nil"));
        Assert.Throws<JsonPathNotFoundException>(() => token.GetRequiredNullableString("missing"));
        Assert.Throws<JsonValueTypeException>(() => token.GetRequiredNullableString("bool"));
    }

    [Fact]
    public void JToken_nullable_readers_cover_all_types()
    {
        var token = JToken.Parse(Json);

        Assert.True(token.TryGetNullableBoolean("bool", out var b)); Assert.True(b);
        Assert.True(token.TryGetNullableBoolean("nil", out b)); Assert.Null(b);
        Assert.False(token.TryGetNullableBoolean("missing", out _));
        Assert.False(token.TryGetNullableBoolean("str", out _));
        Assert.Null(token.GetRequiredNullableBoolean("nil"));
        Assert.Throws<JsonPathNotFoundException>(() => token.GetRequiredNullableBoolean("missing"));
        Assert.Throws<JsonValueTypeException>(() => token.GetRequiredNullableBoolean("str"));

        Assert.True(token.TryGetNullableInt32("int32", out var i32)); Assert.Equal(int.MaxValue, i32);
        Assert.True(token.TryGetNullableInt32("nil", out i32)); Assert.Null(i32);
        Assert.False(token.TryGetNullableInt32("missing", out _));
        Assert.False(token.TryGetNullableInt32("str", out _));
        Assert.Null(token.GetRequiredNullableInt32("nil"));
        Assert.Throws<JsonPathNotFoundException>(() => token.GetRequiredNullableInt32("missing"));
        Assert.Throws<JsonValueTypeException>(() => token.GetRequiredNullableInt32("str"));

        Assert.True(token.TryGetNullableInt64("int64", out var i64)); Assert.Equal(long.MaxValue, i64);
        Assert.True(token.TryGetNullableInt64("nil", out i64)); Assert.Null(i64);
        Assert.Null(token.GetRequiredNullableInt64("nil"));
        Assert.Throws<JsonPathNotFoundException>(() => token.GetRequiredNullableInt64("missing"));
        Assert.Throws<JsonValueTypeException>(() => token.GetRequiredNullableInt64("str"));

        Assert.True(token.TryGetNullableDecimal("decimal", out var dec)); Assert.Equal(1.5m, dec);
        Assert.True(token.TryGetNullableDecimal("nil", out dec)); Assert.Null(dec);
        Assert.Null(token.GetRequiredNullableDecimal("nil"));
        Assert.Throws<JsonPathNotFoundException>(() => token.GetRequiredNullableDecimal("missing"));

        Assert.True(token.TryGetNullableDouble("double", out var dbl)); Assert.Equal(3.14, dbl);
        Assert.True(token.TryGetNullableDouble("nil", out dbl)); Assert.Null(dbl);
        Assert.Null(token.GetRequiredNullableDouble("nil"));
        Assert.Throws<JsonPathNotFoundException>(() => token.GetRequiredNullableDouble("missing"));

        Assert.True(token.TryGetNullableGuid("guid", out var g));
        Assert.Equal(Guid.Parse("f9c265be-f4a2-4140-ad95-9ed57cd6ef09"), g);
        Assert.True(token.TryGetNullableGuid("nil", out g)); Assert.Null(g);
        Assert.Null(token.GetRequiredNullableGuid("nil"));
        Assert.Throws<JsonPathNotFoundException>(() => token.GetRequiredNullableGuid("missing"));

        Assert.True(token.TryGetNullableDateTime("dt", out var dt));
        Assert.Equal(new DateTime(2024, 1, 15, 10, 30, 0), dt);
        Assert.True(token.TryGetNullableDateTime("nil", out dt)); Assert.Null(dt);
        Assert.Null(token.GetRequiredNullableDateTime("nil"));
        Assert.Throws<JsonPathNotFoundException>(() => token.GetRequiredNullableDateTime("missing"));

        Assert.True(token.TryGetNullableDateTimeOffset("dto", out var dto));
        Assert.Equal(new DateTimeOffset(2024, 1, 15, 10, 30, 0, TimeSpan.FromHours(5)), dto);
        Assert.True(token.TryGetNullableDateTimeOffset("nil", out dto)); Assert.Null(dto);
        Assert.Null(token.GetRequiredNullableDateTimeOffset("nil"));
        Assert.Throws<JsonPathNotFoundException>(() => token.GetRequiredNullableDateTimeOffset("missing"));
    }

    // ── DynamicValueAccessor ─────────────────────────────────────────────────

    private static DynamicValueAccessor MakeDynamic() => DynamicValue.From(new
    {
        str = "hello",
        b = true,
        int32 = int.MaxValue,
        int64 = long.MaxValue,
        dec = 1.5m,
        dbl = 3.14,
        guid = Guid.Parse("f9c265be-f4a2-4140-ad95-9ed57cd6ef09"),
        dt = new DateTime(2024, 1, 15, 10, 30, 0),
        dto = new DateTimeOffset(2024, 1, 15, 10, 30, 0, TimeSpan.FromHours(5)),
        nil = (string?)null,
        nilInt = (int?)null
    });

    [Fact]
    public void DynamicValue_TryGetNullableString_covers_all_states()
    {
        var accessor = MakeDynamic();

        Assert.True(accessor.TryGetNullableString("str", out var val));
        Assert.Equal("hello", val);

        Assert.True(accessor.TryGetNullableString("nil", out val));
        Assert.Null(val);

        Assert.False(accessor.TryGetNullableString("missing", out _));
        Assert.False(accessor.TryGetNullableString("b", out _));
    }

    [Fact]
    public void DynamicValue_GetRequiredNullableString_covers_all_states()
    {
        var accessor = MakeDynamic();

        Assert.Equal("hello", accessor.GetRequiredNullableString("str"));
        Assert.Null(accessor.GetRequiredNullableString("nil"));
        Assert.Throws<JsonPathNotFoundException>(() => accessor.GetRequiredNullableString("missing"));
        Assert.Throws<JsonValueTypeException>(() => accessor.GetRequiredNullableString("b"));
    }

    [Fact]
    public void DynamicValue_nullable_readers_cover_all_types()
    {
        var accessor = MakeDynamic();

        Assert.True(accessor.TryGetNullableBoolean("b", out var bv)); Assert.True(bv);
        Assert.True(accessor.TryGetNullableBoolean("nil", out bv)); Assert.Null(bv);
        Assert.False(accessor.TryGetNullableBoolean("missing", out _));
        Assert.False(accessor.TryGetNullableBoolean("str", out _));
        Assert.Null(accessor.GetRequiredNullableBoolean("nil"));
        Assert.Throws<JsonPathNotFoundException>(() => accessor.GetRequiredNullableBoolean("missing"));
        Assert.Throws<JsonValueTypeException>(() => accessor.GetRequiredNullableBoolean("str"));

        Assert.True(accessor.TryGetNullableInt32("int32", out var i32)); Assert.Equal(int.MaxValue, i32);
        Assert.True(accessor.TryGetNullableInt32("nilInt", out i32)); Assert.Null(i32);
        Assert.False(accessor.TryGetNullableInt32("missing", out _));
        Assert.False(accessor.TryGetNullableInt32("str", out _));
        Assert.Null(accessor.GetRequiredNullableInt32("nilInt"));
        Assert.Throws<JsonPathNotFoundException>(() => accessor.GetRequiredNullableInt32("missing"));
        Assert.Throws<JsonValueTypeException>(() => accessor.GetRequiredNullableInt32("str"));

        Assert.True(accessor.TryGetNullableInt64("int64", out var i64)); Assert.Equal(long.MaxValue, i64);
        Assert.True(accessor.TryGetNullableInt64("nilInt", out i64)); Assert.Null(i64);
        Assert.Null(accessor.GetRequiredNullableInt64("nilInt"));
        Assert.Throws<JsonPathNotFoundException>(() => accessor.GetRequiredNullableInt64("missing"));

        Assert.True(accessor.TryGetNullableDecimal("dec", out var dec)); Assert.Equal(1.5m, dec);
        Assert.True(accessor.TryGetNullableDecimal("nilInt", out dec)); Assert.Null(dec);
        Assert.Null(accessor.GetRequiredNullableDecimal("nilInt"));
        Assert.Throws<JsonPathNotFoundException>(() => accessor.GetRequiredNullableDecimal("missing"));

        Assert.True(accessor.TryGetNullableDouble("dbl", out var dbl)); Assert.Equal(3.14, dbl);
        Assert.True(accessor.TryGetNullableDouble("nilInt", out dbl)); Assert.Null(dbl);
        Assert.Null(accessor.GetRequiredNullableDouble("nilInt"));
        Assert.Throws<JsonPathNotFoundException>(() => accessor.GetRequiredNullableDouble("missing"));

        Assert.True(accessor.TryGetNullableGuid("guid", out var g));
        Assert.Equal(Guid.Parse("f9c265be-f4a2-4140-ad95-9ed57cd6ef09"), g);
        Assert.True(accessor.TryGetNullableGuid("nilInt", out g)); Assert.Null(g);
        Assert.Null(accessor.GetRequiredNullableGuid("nilInt"));
        Assert.Throws<JsonPathNotFoundException>(() => accessor.GetRequiredNullableGuid("missing"));

        Assert.True(accessor.TryGetNullableDateTime("dt", out var dt));
        Assert.Equal(new DateTime(2024, 1, 15, 10, 30, 0), dt);
        Assert.True(accessor.TryGetNullableDateTime("nilInt", out dt)); Assert.Null(dt);
        Assert.Null(accessor.GetRequiredNullableDateTime("nilInt"));
        Assert.Throws<JsonPathNotFoundException>(() => accessor.GetRequiredNullableDateTime("missing"));

        Assert.True(accessor.TryGetNullableDateTimeOffset("dto", out var dto));
        Assert.Equal(new DateTimeOffset(2024, 1, 15, 10, 30, 0, TimeSpan.FromHours(5)), dto);
        Assert.True(accessor.TryGetNullableDateTimeOffset("nilInt", out dto)); Assert.Null(dto);
        Assert.Null(accessor.GetRequiredNullableDateTimeOffset("nilInt"));
        Assert.Throws<JsonPathNotFoundException>(() => accessor.GetRequiredNullableDateTimeOffset("missing"));
    }

    [Fact]
    public void DynamicValue_TryReadDecimalValue_does_not_throw_for_non_finite_floats()
    {
        var accessor = DynamicValue.From(new { v = float.NaN });
        Assert.False(accessor.TryGetDecimal("v", out _));
        Assert.Throws<JsonValueTypeException>(() => accessor.GetRequiredDecimal("v"));

        var accessor2 = DynamicValue.From(new { v = double.PositiveInfinity });
        Assert.False(accessor2.TryGetDecimal("v", out _));
    }
}
