using System.Text.Json;
using StjTokenKit;

namespace StjTokenKit.Tests;

public class JsonSelectionTests
{
    [Fact]
    public void TrySelect_supports_nested_properties_indexes_and_root_selection()
    {
        using var document = JsonDocument.Parse(
            """
            {
              "user": {
                "name": "Ada",
                "middle": null,
                "tags": [
                  { "id": 1 },
                  { "id": 2 }
                ]
              }
            }
            """);

        var root = document.RootElement;

        Assert.True(root.TrySelect(string.Empty, out var selectedRoot));
        Assert.Equal(JsonValueKind.Object, selectedRoot.ValueKind);

        Assert.True(root.TrySelect("user.tags[1].id", out var tagId));
        Assert.Equal(2, tagId.GetInt32());

        Assert.True(root.TrySelect("user.middle", out var middle));
        Assert.Equal(JsonValueKind.Null, middle.ValueKind);
    }

    [Fact]
    public void Presence_helpers_distinguish_missing_null_and_existing_values()
    {
        using var document = JsonDocument.Parse(
            """
            {
              "user": {
                "name": "Ada",
                "middle": null
              }
            }
            """);

        var root = document.RootElement;

        Assert.True(root.Exists("user.name"));
        Assert.True(root.Exists("user.middle"));
        Assert.False(root.Exists("user.missing"));

        Assert.False(root.IsNull("user.name"));
        Assert.True(root.IsNull("user.middle"));
        Assert.False(root.IsNull("user.missing"));

        Assert.Equal(JsonValueKind.String, root.GetValueKind("user.name"));
        Assert.Equal(JsonValueKind.Null, root.GetValueKind("user.middle"));
        Assert.Null(root.GetValueKind("user.missing"));
    }

    [Fact]
    public void SelectRequired_throws_for_missing_path()
    {
        using var document = JsonDocument.Parse("""{ "user": { "name": "Ada" } }""");

        var exception = Assert.Throws<JsonPathNotFoundException>(() => document.SelectRequired("user.age"));

        Assert.Equal("user.age", exception.Path);
    }

    [Theory]
    [InlineData("user..name")]
    [InlineData("user.")]
    [InlineData("items[-1]")]
    [InlineData("items[abc]")]
    [InlineData("items[0")]
    public void Invalid_paths_throw_argument_exception(string path)
    {
        using var document = JsonDocument.Parse("""{ "user": { "name": "Ada" }, "items": [1, 2] }""");

        Assert.Throws<ArgumentException>(() => document.RootElement.TrySelect(path, out _));
    }

    [Fact]
    public void TrySelect_supports_root_arrays()
    {
        using var document = JsonDocument.Parse("""[{ "id": 1 }, { "id": 2 }]""");

        Assert.True(document.TrySelect("[1].id", out var value));
        Assert.Equal(2, value.GetInt32());
    }
}
