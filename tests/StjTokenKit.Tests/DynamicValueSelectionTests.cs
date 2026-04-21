using System.Dynamic;
using StjTokenKit;

namespace StjTokenKit.Tests;

public class DynamicValueSelectionTests
{
    [Fact]
    public void TrySelect_supports_nested_properties_indexes_and_root_selection()
    {
        var root = new
        {
            User = new
            {
                Name = "Ada",
                Middle = (string?)null,
                Tags = new[]
                {
                    new { Id = 1 },
                    new { Id = 2 }
                }
            }
        };

        var accessor = root.AsDynamicValue();

        Assert.True(accessor.TrySelect(string.Empty, out var selectedRoot));
        Assert.Same(root, selectedRoot);

        Assert.True(accessor.TrySelect("User.Tags[1].Id", out var tagId));
        Assert.Equal(2, tagId);

        Assert.True(accessor.TrySelect("User.Middle", out var middle));
        Assert.Null(middle);
    }

    [Fact]
    public void Presence_helpers_distinguish_missing_null_and_existing_values()
    {
        var root = new
        {
            User = new
            {
                Name = "Ada",
                Middle = (string?)null
            }
        };

        var accessor = root.AsDynamicValue();

        Assert.True(accessor.Exists("User.Name"));
        Assert.True(accessor.Exists("User.Middle"));
        Assert.False(accessor.Exists("User.Missing"));

        Assert.False(accessor.IsNull("User.Name"));
        Assert.True(accessor.IsNull("User.Middle"));
        Assert.False(accessor.IsNull("User.Missing"));

        Assert.Equal(typeof(string), accessor.GetValueType("User.Name"));
        Assert.Null(accessor.GetValueType("User.Middle"));
        Assert.Null(accessor.GetValueType("User.Missing"));
    }

    [Fact]
    public void SelectRequired_throws_for_missing_path()
    {
        var accessor = DynamicValue.From(new { User = new { Name = "Ada" } });

        var exception = Assert.Throws<JsonPathNotFoundException>(() => accessor.SelectRequired("User.Age"));

        Assert.Equal("User.Age", exception.Path);
    }

    [Theory]
    [InlineData("User..Name")]
    [InlineData("User.")]
    [InlineData("Items[-1]")]
    [InlineData("Items[abc]")]
    [InlineData("Items[0")]
    public void Invalid_paths_throw_argument_exception(string path)
    {
        var accessor = DynamicValue.From(new { User = new { Name = "Ada" }, Items = new[] { 1, 2 } });

        Assert.Throws<ArgumentException>(() => accessor.TrySelect(path, out _));
    }

    [Fact]
    public void TrySelect_supports_root_arrays()
    {
        var accessor = DynamicValue.From(new object[]
        {
            new { Id = 1 },
            new { Id = 2 }
        });

        Assert.True(accessor.TrySelect("[1].Id", out var value));
        Assert.Equal(2, value);
    }

    [Fact]
    public void Ignore_case_can_be_enabled_for_properties_and_dictionary_keys()
    {
        IDictionary<string, object?> root = new ExpandoObject();
        root["User"] = new ExpandoObject();

        var user = (IDictionary<string, object?>)root["User"]!;
        user["DisplayName"] = "Ada";

        dynamic dynamicRoot = root;
        var accessor = DynamicValue.From(dynamicRoot, ignoreCase: true);

        Assert.True(accessor.TrySelect("user.displayname", out object? value));
        Assert.Equal("Ada", value);
        Assert.Equal("Ada", accessor.GetRequiredString("USER.DISPLAYNAME"));
    }
}
