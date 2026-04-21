using System.Dynamic;
using System.Text.Json;
using StjTokenKit;

namespace StjTokenKit.Tests;

public class DynamicValueReaderTests
{
    [Fact]
    public void String_and_integer_readers_follow_the_behavior_contract()
    {
        var accessor = DynamicValue.From(new
        {
            User = new
            {
                Name = "Ada",
                Age = 42,
                Nickname = (string?)null
            }
        });

        Assert.True(accessor.TryGetString("User.Name", out var name));
        Assert.Equal("Ada", name);
        Assert.Equal("Ada", accessor.GetRequiredString("User.Name"));
        Assert.Equal("fallback", accessor.GetStringOrDefault("User.Nickname", "fallback"));
        Assert.Equal("fallback", accessor.GetStringOrDefault("User.Missing", "fallback"));

        var stringTypeException = Assert.Throws<JsonValueTypeException>(() => accessor.GetStringOrDefault("User.Age", "fallback"));
        Assert.Equal("User.Age", stringTypeException.Path);
        Assert.Equal(typeof(int).FullName, stringTypeException.ActualType);

        Assert.True(accessor.TryGetInt32("User.Age", out var age));
        Assert.Equal(42, age);
        Assert.Equal(42, accessor.GetRequiredInt32("User.Age"));
        Assert.False(accessor.TryGetInt32("User.Name", out _));
        Assert.False(accessor.TryGetInt32("User.Nickname", out _));
        Assert.False(accessor.TryGetInt32("User.Missing", out _));
        Assert.Equal(-1, accessor.GetInt32OrDefault("User.Nickname", -1));
        Assert.Equal(-1, accessor.GetInt32OrDefault("User.Missing", -1));

        var nullException = Assert.Throws<JsonValueNullException>(() => accessor.GetRequiredInt32("User.Nickname"));
        Assert.Equal("User.Nickname", nullException.Path);

        var missingException = Assert.Throws<JsonPathNotFoundException>(() => accessor.GetRequiredInt32("User.Missing"));
        Assert.Equal("User.Missing", missingException.Path);

        var intTypeException = Assert.Throws<JsonValueTypeException>(() => accessor.GetRequiredInt32("User.Name"));
        Assert.Equal("User.Name", intTypeException.Path);
        Assert.Equal("Int32", intTypeException.ExpectedType);
        Assert.Equal(typeof(string).FullName, intTypeException.ActualType);
    }

    [Fact]
    public void Numeric_guid_datetime_and_decimal_readers_work()
    {
        var id = Guid.Parse("f9c265be-f4a2-4140-ad95-9ed57cd6ef09");
        var created = DateTime.Parse("2024-01-02T03:04:05Z").ToUniversalTime();
        var createdOffset = DateTimeOffset.Parse("2024-01-02T03:04:05+00:00");

        var accessor = DynamicValue.From(new
        {
            Active = true,
            Id = id,
            Created = created,
            CreatedOffset = createdOffset,
            Price = 12.5m,
            Count = 42L
        });

        Assert.True(accessor.TryGetBoolean("Active", out var active));
        Assert.True(active);
        Assert.Equal(id, accessor.GetRequiredGuid("Id"));
        Assert.Equal(12.5m, accessor.GetRequiredDecimal("Price"));
        Assert.Equal(12.5d, accessor.GetRequiredDouble("Price"));
        Assert.Equal(42, accessor.GetRequiredInt32("Count"));
        Assert.Equal(created, accessor.GetRequiredDateTime("Created").ToUniversalTime());
        Assert.Equal(createdOffset, accessor.GetRequiredDateTimeOffset("CreatedOffset"));
    }

    [Fact]
    public void Number_readers_treat_out_of_range_values_as_wrong_type()
    {
        var accessor = DynamicValue.From(new { Big = 2147483648L });

        Assert.False(accessor.TryGetInt32("Big", out _));

        var exception = Assert.Throws<JsonValueTypeException>(() => accessor.GetRequiredInt32("Big"));

        Assert.Equal("Big", exception.Path);
        Assert.Equal("Int32", exception.ExpectedType);
        Assert.Equal(typeof(long).FullName, exception.ActualType);
    }

    [Fact]
    public void Object_readers_support_assignable_and_roundtrip_values()
    {
        dynamic root = new ExpandoObject();
        root.Payload = new ExpandoObject();
        root.Payload.Person = new ExpandoObject();
        root.Payload.Person.Name = "Ada";
        root.Payload.Person.Age = 42;
        root.NullPerson = null;
        root.WrongShape = "Ada";
        root.DirectPerson = new Person("Grace", 99);

        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        var accessor = DynamicValue.From(root, ignoreCase: true);

        Assert.True(accessor.TryGetObject("payload.person", out Person? person, options));
        Assert.NotNull(person);
        Assert.Equal("Ada", person.Name);
        Assert.Equal(42, person.Age);

        var requiredPerson = accessor.GetRequiredObject<Person>("payload.person", options);
        Assert.Equal("Ada", requiredPerson.Name);

        Assert.True(accessor.TryGetObject("directperson", out Person? directPerson, options));
        Assert.Equal("Grace", directPerson!.Name);

        Assert.False(accessor.TryGetObject<Person>("nullperson", out Person? _));
        Assert.False(accessor.TryGetObject<Person>("missing", out Person? _));

        var fallback = new Person("Fallback", -1);
        var defaulted = accessor.GetObjectOrDefault("missing", fallback, options);
        Assert.Same(fallback, defaulted);

        var nullException = Assert.Throws<JsonValueNullException>(() => accessor.GetRequiredObject<Person>("nullperson", options));
        Assert.Equal("nullperson", nullException.Path);

        var missingException = Assert.Throws<JsonPathNotFoundException>(() => accessor.GetRequiredObject<Person>("missing", options));
        Assert.Equal("missing", missingException.Path);

        var typeException = Assert.Throws<JsonValueTypeException>(() => accessor.GetRequiredObject<Person>("wrongshape", options));
        Assert.Equal("wrongshape", typeException.Path);
        Assert.Equal(typeof(Person).FullName, typeException.ExpectedType);
        Assert.Equal(typeof(string).FullName, typeException.ActualType);
    }

    private sealed record Person(string Name, int Age);
}
