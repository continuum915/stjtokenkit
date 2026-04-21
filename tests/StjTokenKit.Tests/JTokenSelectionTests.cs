using Newtonsoft.Json.Linq;
using StjTokenKit;

namespace StjTokenKit.Tests;

public class JTokenSelectionTests
{
    [Fact]
    public void TrySelect_supports_nested_properties_indexes_and_root_selection()
    {
        var root = JToken.Parse(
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

        Assert.True(root.TrySelect(string.Empty, out var selectedRoot));
        Assert.Equal(JTokenType.Object, selectedRoot!.Type);

        Assert.True(root.TrySelect("user.tags[1].id", out var tagId));
        Assert.Equal(2, tagId!.Value<int>());

        Assert.True(root.TrySelect("user.middle", out var middle));
        Assert.Equal(JTokenType.Null, middle!.Type);
    }

    [Fact]
    public void Presence_helpers_distinguish_missing_null_and_existing_values()
    {
        var root = JToken.Parse(
            """
            {
              "user": {
                "name": "Ada",
                "middle": null
              }
            }
            """);

        Assert.True(root.Exists("user.name"));
        Assert.True(root.Exists("user.middle"));
        Assert.False(root.Exists("user.missing"));

        Assert.False(root.IsNull("user.name"));
        Assert.True(root.IsNull("user.middle"));
        Assert.False(root.IsNull("user.missing"));

        Assert.Equal(JTokenType.String, root.GetTokenType("user.name"));
        Assert.Equal(JTokenType.Null, root.GetTokenType("user.middle"));
        Assert.Null(root.GetTokenType("user.missing"));
    }

    [Fact]
    public void SelectRequired_throws_for_missing_path()
    {
        var root = JToken.Parse("""{ "user": { "name": "Ada" } }""");

        var exception = Assert.Throws<JsonPathNotFoundException>(() => root.SelectRequired("user.age"));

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
        var root = JToken.Parse("""{ "user": { "name": "Ada" }, "items": [1, 2] }""");

        Assert.Throws<ArgumentException>(() => root.TrySelect(path, out _));
    }

    [Fact]
    public void TrySelect_supports_root_arrays()
    {
        var root = JToken.Parse("""[{ "id": 1 }, { "id": 2 }]""");

        Assert.True(root.TrySelect("[1].id", out var value));
        Assert.Equal(2, value!.Value<int>());
    }
}
