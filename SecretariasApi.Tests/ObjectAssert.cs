using System.Reflection;

namespace SecretariasApi.Tests;

internal static class ObjectAssert
{
    public static T Property<T>(object target, string name)
    {
        var property = target.GetType().GetProperty(name, BindingFlags.Instance | BindingFlags.Public);
        Assert.NotNull(property);
        var value = property!.GetValue(target);
        Assert.IsAssignableFrom<T>(value);
        return (T)value!;
    }

    public static object? PropertyOrNull(object target, string name)
    {
        var property = target.GetType().GetProperty(name, BindingFlags.Instance | BindingFlags.Public);
        Assert.NotNull(property);
        return property!.GetValue(target);
    }
}
