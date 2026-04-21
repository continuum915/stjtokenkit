using StjTokenKit;

namespace StjTokenKit.Tests;

public class BootstrapSmokeTests
{
    [Fact]
    public void Package_surface_types_exist()
    {
        Assert.NotNull(typeof(DynamicValue));
        Assert.NotNull(typeof(DynamicValueAccessor));
        Assert.NotNull(typeof(DynamicValueExtensions));
        Assert.NotNull(typeof(JsonElementExtensions));
        Assert.NotNull(typeof(JsonDocumentExtensions));
        Assert.NotNull(typeof(JTokenExtensions));
        Assert.NotNull(typeof(JsonPathNotFoundException));
        Assert.NotNull(typeof(JsonValueNullException));
        Assert.NotNull(typeof(JsonValueTypeException));
    }
}
