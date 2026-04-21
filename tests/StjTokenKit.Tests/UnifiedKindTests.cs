using System.Text.Json;
using Newtonsoft.Json.Linq;
using StjTokenKit;

namespace StjTokenKit.Tests;

public class UnifiedKindTests
{
    private const string Json = """
    {
        "obj": {},
        "arr": [],
        "str": "hello",
        "num": 123,
        "bool": true,
        "nil": null
    }
    """;

    [Fact]
    public void GetKind_is_consistent_across_models()
    {
        using var stj = JsonDocument.Parse(Json);
        var nj = JToken.Parse(Json);
        var clr = DynamicValue.From(new Dictionary<string, object?>
        {
            ["obj"] = new Dictionary<string, object>(),
            ["arr"] = new List<object>(),
            ["str"] = "hello",
            ["num"] = 123,
            ["bool"] = true,
            ["nil"] = null
        });

        AssertKind(stj.GetKind, nj.GetKind, clr.GetKind, "obj", StjValueKind.Object);
        AssertKind(stj.GetKind, nj.GetKind, clr.GetKind, "arr", StjValueKind.Array);
        AssertKind(stj.GetKind, nj.GetKind, clr.GetKind, "str", StjValueKind.String);
        AssertKind(stj.GetKind, nj.GetKind, clr.GetKind, "num", StjValueKind.Number);
        AssertKind(stj.GetKind, nj.GetKind, clr.GetKind, "bool", StjValueKind.Boolean);
        AssertKind(stj.GetKind, nj.GetKind, clr.GetKind, "nil", StjValueKind.Null);
        AssertKind(stj.GetKind, nj.GetKind, clr.GetKind, "missing", StjValueKind.Missing);
    }

    [Fact]
    public void Dom_specific_kind_accessors_return_correct_values()
    {
        using var stj = JsonDocument.Parse(Json);
        var nj = JToken.Parse(Json);
        var clr = DynamicValue.From(new Dictionary<string, object?>
        {
            ["obj"] = new Dictionary<string, object>(),
            ["str"] = "hello",
            ["num"] = 123,
            ["nil"] = null
        });

        Assert.Equal(JsonValueKind.Object, stj.GetValueKind("obj"));
        Assert.Equal(JsonValueKind.String, stj.GetValueKind("str"));
        Assert.Equal(JsonValueKind.Number, stj.GetValueKind("num"));
        Assert.Equal(JsonValueKind.Null, stj.GetValueKind("nil"));
        Assert.Null(stj.GetValueKind("missing"));

        Assert.Equal(JTokenType.Object, nj.GetTokenType("obj"));
        Assert.Equal(JTokenType.String, nj.GetTokenType("str"));
        Assert.Equal(JTokenType.Integer, nj.GetTokenType("num"));
        Assert.Equal(JTokenType.Null, nj.GetTokenType("nil"));
        Assert.Null(nj.GetTokenType("missing"));

        Assert.Equal(typeof(Dictionary<string, object>), clr.GetValueType("obj"));
        Assert.Equal(typeof(string), clr.GetValueType("str"));
        Assert.Equal(typeof(int), clr.GetValueType("num"));
        Assert.Null(clr.GetValueType("nil"));
        Assert.Null(clr.GetValueType("missing"));
    }

    [Fact]
    public void JToken_Undefined_maps_to_Missing_not_Null()
    {
        var token = JValue.CreateUndefined();
        Assert.Equal(StjValueKind.Missing, token.GetKind(""));
    }

    private void AssertKind(
        Func<string, StjValueKind> stj,
        Func<string, StjValueKind> nj,
        Func<string, StjValueKind> clr,
        string path,
        StjValueKind expected)
    {
        Assert.Equal(expected, stj(path));
        Assert.Equal(expected, nj(path));
        Assert.Equal(expected, clr(path));
    }
}
