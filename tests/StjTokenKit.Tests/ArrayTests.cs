using System.Text.Json;
using Newtonsoft.Json.Linq;
using StjTokenKit;

namespace StjTokenKit.Tests;

public class ArrayTests
{
    private const string Json = """
        {
            "nums": [1, 2, 3],
            "strs": ["a", "b"],
            "nested": { "items": [10, 20] },
            "nil": null,
            "scalar": 42
        }
        """;

    // ── GetArrayLength ────────────────────────────────────────────────────────

    [Fact]
    public void GetArrayLength_returns_count_for_valid_array()
    {
        using var doc = JsonDocument.Parse(Json);
        Assert.Equal(3, doc.GetArrayLength("nums"));
        Assert.Equal(2, doc.GetArrayLength("strs"));
        Assert.Equal(2, doc.GetArrayLength("nested.items"));
    }

    [Fact]
    public void GetArrayLength_returns_null_for_missing_null_or_non_array()
    {
        using var doc = JsonDocument.Parse(Json);
        Assert.Null(doc.GetArrayLength("missing"));
        Assert.Null(doc.GetArrayLength("nil"));
        Assert.Null(doc.GetArrayLength("scalar"));

        var token = JToken.Parse(Json);
        Assert.Null(token.GetArrayLength("missing"));
        Assert.Null(token.GetArrayLength("nil"));
        Assert.Null(token.GetArrayLength("scalar"));

        var accessor = DynamicValue.From(new
        {
            nums = new[] { 1, 2, 3 },
            nil = (int[]?)null,
            scalar = 42
        });
        Assert.Equal(3, accessor.GetArrayLength("nums"));
        Assert.Null(accessor.GetArrayLength("missing"));
        Assert.Null(accessor.GetArrayLength("nil"));
        Assert.Null(accessor.GetArrayLength("scalar"));
    }

    [Fact]
    public void GetArrayLength_is_consistent_across_models()
    {
        using var stj = JsonDocument.Parse(Json);
        var nj = JToken.Parse(Json);
        var clr = DynamicValue.From(new { nums = new[] { 1, 2, 3 }, strs = new[] { "a", "b" } });

        Assert.Equal(3, stj.GetArrayLength("nums"));
        Assert.Equal(3, nj.GetArrayLength("nums"));
        Assert.Equal(3, clr.GetArrayLength("nums"));

        Assert.Equal(2, stj.GetArrayLength("strs"));
        Assert.Equal(2, nj.GetArrayLength("strs"));
        Assert.Equal(2, clr.GetArrayLength("strs"));
    }

    // ── TryGetArray ───────────────────────────────────────────────────────────

    [Fact]
    public void TryGetArray_returns_true_for_valid_array()
    {
        using var doc = JsonDocument.Parse(Json);
        Assert.True(doc.TryGetArray<int>("nums", out var nums));
        Assert.Equal([1, 2, 3], nums);

        var token = JToken.Parse(Json);
        Assert.True(token.TryGetArray<int>("nums", out nums));
        Assert.Equal([1, 2, 3], nums);

        var accessor = DynamicValue.From(new { nums = new[] { 1, 2, 3 } });
        Assert.True(accessor.TryGetArray<int>("nums", out nums));
        Assert.Equal([1, 2, 3], nums);
    }

    [Fact]
    public void TryGetArray_returns_false_for_missing_or_null()
    {
        using var doc = JsonDocument.Parse(Json);
        Assert.False(doc.TryGetArray<int>("missing", out _));
        Assert.False(doc.TryGetArray<int>("nil", out _));

        var token = JToken.Parse(Json);
        Assert.False(token.TryGetArray<int>("missing", out _));
        Assert.False(token.TryGetArray<int>("nil", out _));

        var accessor = DynamicValue.From(new { nil = (int[]?)null });
        Assert.False(accessor.TryGetArray<int>("missing", out _));
        Assert.False(accessor.TryGetArray<int>("nil", out _));
    }

    [Fact]
    public void TryGetArray_returns_false_for_non_array()
    {
        using var doc = JsonDocument.Parse(Json);
        Assert.False(doc.TryGetArray<int>("scalar", out _));

        var token = JToken.Parse(Json);
        Assert.False(token.TryGetArray<int>("scalar", out _));

        var accessor = DynamicValue.From(new { scalar = 42 });
        Assert.False(accessor.TryGetArray<int>("scalar", out _));
    }

    // ── GetRequiredArray ──────────────────────────────────────────────────────

    [Fact]
    public void GetRequiredArray_returns_array_for_valid_path()
    {
        using var doc = JsonDocument.Parse(Json);
        Assert.Equal([1, 2, 3], doc.GetRequiredArray<int>("nums"));
        Assert.Equal(["a", "b"], doc.GetRequiredArray<string>("strs"));

        var token = JToken.Parse(Json);
        Assert.Equal([1, 2, 3], token.GetRequiredArray<int>("nums"));

        var accessor = DynamicValue.From(new { nums = new[] { 1, 2, 3 } });
        Assert.Equal([1, 2, 3], accessor.GetRequiredArray<int>("nums"));
    }

    [Fact]
    public void GetRequiredArray_throws_for_missing_path()
    {
        using var doc = JsonDocument.Parse(Json);
        Assert.Throws<JsonPathNotFoundException>(() => doc.GetRequiredArray<int>("missing"));

        var token = JToken.Parse(Json);
        Assert.Throws<JsonPathNotFoundException>(() => token.GetRequiredArray<int>("missing"));

        var accessor = DynamicValue.From(new { });
        Assert.Throws<JsonPathNotFoundException>(() => accessor.GetRequiredArray<int>("missing"));
    }

    [Fact]
    public void GetRequiredArray_throws_for_null_value()
    {
        using var doc = JsonDocument.Parse(Json);
        Assert.Throws<JsonValueNullException>(() => doc.GetRequiredArray<int>("nil"));

        var token = JToken.Parse(Json);
        Assert.Throws<JsonValueNullException>(() => token.GetRequiredArray<int>("nil"));

        var accessor = DynamicValue.From(new { nil = (int[]?)null });
        Assert.Throws<JsonValueNullException>(() => accessor.GetRequiredArray<int>("nil"));
    }

    [Fact]
    public void GetRequiredArray_throws_for_non_array()
    {
        using var doc = JsonDocument.Parse(Json);
        Assert.Throws<JsonValueTypeException>(() => doc.GetRequiredArray<int>("scalar"));

        var token = JToken.Parse(Json);
        Assert.Throws<JsonValueTypeException>(() => token.GetRequiredArray<int>("scalar"));

        var accessor = DynamicValue.From(new { scalar = 42 });
        Assert.Throws<JsonValueTypeException>(() => accessor.GetRequiredArray<int>("scalar"));
    }

    // ── GetArrayOrDefault ─────────────────────────────────────────────────────

    [Fact]
    public void GetArrayOrDefault_returns_array_for_valid_path()
    {
        using var doc = JsonDocument.Parse(Json);
        Assert.Equal([1, 2, 3], doc.GetArrayOrDefault<int>("nums"));

        var token = JToken.Parse(Json);
        Assert.Equal([1, 2, 3], token.GetArrayOrDefault<int>("nums"));

        var accessor = DynamicValue.From(new { nums = new[] { 1, 2, 3 } });
        Assert.Equal([1, 2, 3], accessor.GetArrayOrDefault<int>("nums"));
    }

    [Fact]
    public void GetArrayOrDefault_returns_default_for_missing_or_null()
    {
        var fallback = new[] { -1 };

        using var doc = JsonDocument.Parse(Json);
        Assert.Same(fallback, doc.GetArrayOrDefault<int>("missing", fallback));
        Assert.Same(fallback, doc.GetArrayOrDefault<int>("nil", fallback));

        var token = JToken.Parse(Json);
        Assert.Same(fallback, token.GetArrayOrDefault<int>("missing", fallback));
        Assert.Same(fallback, token.GetArrayOrDefault<int>("nil", fallback));

        var accessor = DynamicValue.From(new { nil = (int[]?)null });
        Assert.Same(fallback, accessor.GetArrayOrDefault<int>("missing", fallback));
        Assert.Same(fallback, accessor.GetArrayOrDefault<int>("nil", fallback));
    }

    [Fact]
    public void GetArrayOrDefault_throws_for_non_array()
    {
        using var doc = JsonDocument.Parse(Json);
        Assert.Throws<JsonValueTypeException>(() => doc.GetArrayOrDefault<int>("scalar"));

        var token = JToken.Parse(Json);
        Assert.Throws<JsonValueTypeException>(() => token.GetArrayOrDefault<int>("scalar"));

        var accessor = DynamicValue.From(new { scalar = 42 });
        Assert.Throws<JsonValueTypeException>(() => accessor.GetArrayOrDefault<int>("scalar"));
    }

    // ── Object arrays ─────────────────────────────────────────────────────────

    [Fact]
    public void Array_readers_work_with_object_element_types()
    {
        // PascalCase keys to satisfy case-sensitive STJ deserialization without extra options
        const string json = """{ "items": [{"Id": 1, "Name": "a"}, {"Id": 2, "Name": "b"}] }""";

        using var doc = JsonDocument.Parse(json);
        var items = doc.GetRequiredArray<Item>("items");
        Assert.Equal(2, items.Length);
        Assert.Equal(1, items[0].Id);
        Assert.Equal("b", items[1].Name);

        var token = JToken.Parse(json);
        var tokenItems = token.GetRequiredArray<Item>("items");
        Assert.Equal(2, tokenItems.Length);
        Assert.Equal("a", tokenItems[0].Name);
    }

    // ── DynamicValue with List<T> (non-array IList) ───────────────────────────

    [Fact]
    public void DynamicValue_GetArrayLength_works_with_List()
    {
        var accessor = DynamicValue.From(new { nums = new List<int> { 1, 2, 3, 4 } });
        Assert.Equal(4, accessor.GetArrayLength("nums"));
    }

    [Fact]
    public void DynamicValue_GetRequiredArray_works_with_List()
    {
        var accessor = DynamicValue.From(new { nums = new List<int> { 10, 20, 30 } });
        Assert.Equal([10, 20, 30], accessor.GetRequiredArray<int>("nums"));
    }

    private sealed record Item(int Id, string Name);
}
