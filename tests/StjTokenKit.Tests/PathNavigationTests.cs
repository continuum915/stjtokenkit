using System.Text.Json;
using Newtonsoft.Json.Linq;
using StjTokenKit;

namespace StjTokenKit.Tests;

public class PathNavigationTests
{
    [Fact]
    public void Quoted_properties_work_on_JsonElement()
    {
        using var doc = JsonDocument.Parse("""{ "foo.bar": { "baz": 42 }, "normal": 1 }""");
        var element = doc.RootElement;

        Assert.True(element.TrySelect("['foo.bar'].baz", out var value));
        Assert.Equal(42, value.GetInt32());

        Assert.True(element.TrySelect("[\"foo.bar\"].baz", out value));
        Assert.Equal(42, value.GetInt32());
    }

    [Fact]
    public void Quoted_properties_work_on_JToken()
    {
        var token = JToken.Parse("""{ "foo.bar": { "baz": 42 }, "normal": 1 }""");

        Assert.True(token.TrySelect("['foo.bar'].baz", out var value));
        Assert.Equal(42, (int)value!);

        Assert.True(token.TrySelect("[\"foo.bar\"].baz", out value));
        Assert.Equal(42, (int)value!);
    }

    [Fact]
    public void Quoted_properties_work_on_DynamicValue()
    {
        var root = new Dictionary<string, object>
        {
            ["foo.bar"] = new { baz = 42 },
            ["normal"] = 1
        };
        var accessor = DynamicValue.From(root);

        Assert.True(accessor.TrySelect("['foo.bar'].baz", out var value));
        Assert.Equal(42, accessor.GetRequiredInt32("['foo.bar'].baz"));

        Assert.True(accessor.TrySelect("[\"foo.bar\"].baz", out value));
        Assert.Equal(42, accessor.GetRequiredInt32("[\"foo.bar\"].baz"));
    }

    [Fact]
    public void Mixed_quoted_and_dotted_paths_work()
    {
        using var doc = JsonDocument.Parse("""{ "a": { "b.c": [ { "d": 100 } ] } }""");
        Assert.Equal(100, doc.GetRequiredInt32("a['b.c'][0].d"));
    }

    [Fact]
    public void IReadOnlyList_indexing_works_on_DynamicValue()
    {
        // IReadOnlyList<T> without IList — custom readonly collection
        var readOnlyList = new ReadOnlyListWrapper<int>([10, 20, 30]);
        var accessor = DynamicValue.From(new { items = readOnlyList });

        Assert.Equal(10, accessor.GetRequiredInt32("items[0]"));
        Assert.Equal(30, accessor.GetRequiredInt32("items[2]"));
        Assert.False(accessor.Exists("items[5]"));
    }

    [Fact]
    public void Root_array_access_works_on_all_models()
    {
        using var doc = JsonDocument.Parse("""[{ "id": 1 }, { "id": 2 }]""");
        Assert.Equal(1, doc.GetRequiredInt32("[0].id"));
        Assert.Equal(2, doc.GetRequiredInt32("[1].id"));
        Assert.False(doc.Exists("[5].id"));

        var token = JToken.Parse("""[{ "id": 1 }, { "id": 2 }]""");
        Assert.Equal(1, token.GetRequiredInt32("[0].id"));
        Assert.Equal(2, token.GetRequiredInt32("[1].id"));
        Assert.False(token.Exists("[5].id"));

        var accessor = DynamicValue.From(new[] { new { id = 1 }, new { id = 2 } });
        Assert.Equal(1, accessor.GetRequiredInt32("[0].id"));
        Assert.Equal(2, accessor.GetRequiredInt32("[1].id"));
        Assert.False(accessor.Exists("[5].id"));
    }

    [Fact]
    public void Invalid_paths_throw_ArgumentException()
    {
        using var doc = JsonDocument.Parse("{}");
        
        void AssertInvalid(string path)
        {
            try
            {
                doc.Exists(path);
                Assert.Fail($"Path '{path}' should have been invalid.");
            }
            catch (ArgumentException)
            {
            }
        }

        AssertInvalid(".");
        AssertInvalid("..");
        AssertInvalid("a.");
        AssertInvalid("a..");
        AssertInvalid("['unclosed");
        AssertInvalid("[0");

        using var docWithA = JsonDocument.Parse("""{"a": 1}""");
        Assert.Throws<ArgumentException>(() => docWithA.Exists("a."));
    }
}

/// <summary>Implements IReadOnlyList&lt;T&gt; without also implementing IList, to exercise the fallback indexing path.</summary>
file sealed class ReadOnlyListWrapper<T>(T[] items) : IReadOnlyList<T>
{
    public T this[int index] => items[index];
    public int Count => items.Length;
    public IEnumerator<T> GetEnumerator() => ((IEnumerable<T>)items).GetEnumerator();
    System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => items.GetEnumerator();
}
