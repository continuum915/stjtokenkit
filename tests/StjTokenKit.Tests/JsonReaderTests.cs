using System.Text.Json;
using StjTokenKit;

namespace StjTokenKit.Tests;

public class JsonReaderTests
{
    [Fact]
    public void String_and_integer_readers_follow_the_behavior_contract()
    {
        using var document = JsonDocument.Parse(
            """
            {
              "user": {
                "name": "Ada",
                "age": 42,
                "nickname": null
              }
            }
            """);

        var root = document.RootElement;

        Assert.True(root.TryGetString("user.name", out var name));
        Assert.Equal("Ada", name);
        Assert.Equal("Ada", root.GetRequiredString("user.name"));
        Assert.Equal("fallback", root.GetStringOrDefault("user.nickname", "fallback"));
        Assert.Equal("fallback", root.GetStringOrDefault("user.missing", "fallback"));

        var stringTypeException = Assert.Throws<JsonValueTypeException>(() => root.GetStringOrDefault("user.age", "fallback"));
        Assert.Equal("user.age", stringTypeException.Path);
        Assert.Equal(JsonValueKind.Number, stringTypeException.ActualKind);

        Assert.True(root.TryGetInt32("user.age", out var age));
        Assert.Equal(42, age);
        Assert.Equal(42, root.GetRequiredInt32("user.age"));
        Assert.False(root.TryGetInt32("user.name", out _));
        Assert.False(root.TryGetInt32("user.nickname", out _));
        Assert.False(root.TryGetInt32("user.missing", out _));
        Assert.Equal(-1, root.GetInt32OrDefault("user.nickname", -1));
        Assert.Equal(-1, root.GetInt32OrDefault("user.missing", -1));

        var nullException = Assert.Throws<JsonValueNullException>(() => root.GetRequiredInt32("user.nickname"));
        Assert.Equal("user.nickname", nullException.Path);

        var missingException = Assert.Throws<JsonPathNotFoundException>(() => root.GetRequiredInt32("user.missing"));
        Assert.Equal("user.missing", missingException.Path);

        var intTypeException = Assert.Throws<JsonValueTypeException>(() => root.GetRequiredInt32("user.name"));
        Assert.Equal("user.name", intTypeException.Path);
        Assert.Equal("Int32", intTypeException.ExpectedType);
        Assert.Equal(JsonValueKind.String, intTypeException.ActualKind);
    }

    [Fact]
    public void Boolean_guid_datetime_and_decimal_readers_work()
    {
        var id = Guid.Parse("f9c265be-f4a2-4140-ad95-9ed57cd6ef09");

        using var document = JsonDocument.Parse(
            $$"""
            {
              "active": true,
              "id": "{{id}}",
              "created": "2024-01-02T03:04:05Z",
              "createdOffset": "2024-01-02T03:04:05+00:00",
              "price": 12.5
            }
            """);

        Assert.True(document.TryGetBoolean("active", out var active));
        Assert.True(active);
        Assert.Equal(id, document.GetRequiredGuid("id"));
        Assert.Equal(12.5m, document.GetRequiredDecimal("price"));
        Assert.Equal(12.5d, document.GetRequiredDouble("price"));
        Assert.Equal(DateTime.Parse("2024-01-02T03:04:05Z").ToUniversalTime(), document.GetRequiredDateTime("created").ToUniversalTime());
        Assert.Equal(DateTimeOffset.Parse("2024-01-02T03:04:05+00:00"), document.GetRequiredDateTimeOffset("createdOffset"));
    }

    [Fact]
    public void Number_readers_treat_out_of_range_values_as_wrong_type()
    {
        using var document = JsonDocument.Parse("""{ "big": 2147483648 }""");

        Assert.False(document.TryGetInt32("big", out _));

        var exception = Assert.Throws<JsonValueTypeException>(() => document.GetRequiredInt32("big"));

        Assert.Equal("big", exception.Path);
        Assert.Equal("Int32", exception.ExpectedType);
        Assert.Equal(JsonValueKind.Number, exception.ActualKind);
    }

    [Fact]
    public void Object_readers_deserialize_nested_values_and_preserve_contract()
    {
        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        using var document = JsonDocument.Parse(
            """
            {
              "payload": {
                "person": {
                  "name": "Ada",
                  "age": 42
                }
              },
              "nullPerson": null,
              "wrongShape": "Ada"
            }
            """);

        Assert.True(document.TryGetObject("payload.person", out Person? person, options));
        Assert.NotNull(person);
        Assert.Equal("Ada", person.Name);
        Assert.Equal(42, person.Age);

        var requiredPerson = document.GetRequiredObject<Person>("payload.person", options);
        Assert.Equal("Ada", requiredPerson.Name);

        Assert.False(document.TryGetObject<Person>("nullPerson", out _));
        Assert.False(document.TryGetObject<Person>("missing", out _));

        var fallback = new Person("Fallback", -1);
        var defaulted = document.GetObjectOrDefault("missing", fallback);
        Assert.Same(fallback, defaulted);

        var nullException = Assert.Throws<JsonValueNullException>(() => document.GetRequiredObject<Person>("nullPerson"));
        Assert.Equal("nullPerson", nullException.Path);

        var missingException = Assert.Throws<JsonPathNotFoundException>(() => document.GetRequiredObject<Person>("missing"));
        Assert.Equal("missing", missingException.Path);

        var typeException = Assert.Throws<JsonValueTypeException>(() => document.GetRequiredObject<Person>("wrongShape", options));
        Assert.Equal("wrongShape", typeException.Path);
        Assert.Equal(typeof(Person).FullName, typeException.ExpectedType);
        Assert.Equal(JsonValueKind.String, typeException.ActualKind);
    }

    private sealed record Person(string Name, int Age);
}
