using System.Reflection;

namespace Arinc424.Attributes;

using Linking;

/**<summary>
Specifies <see cref="IIdentity.Identifier"/> range for strong typed relation.
</summary>
<inheritdoc/>*/
[AttributeUsage(AttributeTargets.Property, AllowMultiple = true)]
internal sealed class KnownAttribute(int left, int right) : LinkAttribute(left, right)
{
    internal override Link<R> GetLink<R>(
        Supplement supp,
        PropertyInfo property,
        IcaoAttribute? icao,
        PortAttribute? port)
    {
        var info = GetInfo(property.GetAttributeBy<IcaoAttribute>(supp) ?? icao, port);

        var known = typeof(Known<,>).MakeGenericType(typeof(R), property.PropertyType);

        return (Link<R>)Activator.CreateInstance(known, property, info, false)!;
    }
}

/// <inheritdoc/>
[AttributeUsage(AttributeTargets.Property, AllowMultiple = true)]
internal sealed class KnownAttribute<T>(int left, int right) : LinkAttribute(left, right)
    where T : Record424
{
    internal override Link<R> GetLink<R>(
        Supplement supp,
        PropertyInfo property,
        IcaoAttribute? icao,
        PortAttribute? port)
    {
        var info = GetInfo(property.GetAttributeBy<IcaoAttribute>(supp) ?? icao, port);

        if (!typeof(T).IsSubclassOf(property.PropertyType)) /// will never be thrown if integrity tests are passed
            throw new Exception($"Known type '{typeof(T)}' is not compatible with polymorphic {typeof(R).Name}.{property.Name} property.");

        var known = typeof(Known<,>).MakeGenericType(typeof(R), typeof(T));

        return (Link<R>)Activator.CreateInstance(known, property, info, true)!;
    }
}
