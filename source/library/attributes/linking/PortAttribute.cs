using System.Reflection;

namespace Arinc424.Attributes;

using Linking;

/**<summary>
Specifies <c>Airport/Heliport</c> identifier range.
</summary>
<inheritdoc/>*/
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Property, AllowMultiple = true, Inherited = true)]
internal class PortAttribute(int left, int right) : LinkAttribute(left, right)
{
    internal override Link<R> GetLink<R>(
        Supplement supp,
        PropertyInfo property,
        IcaoAttribute? icao,
        PortAttribute? port)
    {
        icao = property.GetAttributeBy<IcaoAttribute>(supp) ?? icao /// will never be thrown if integrity tests are passed
            ?? throw new Exception($"No '{nameof(IcaoAttribute)}' was found for {typeof(R).Name}.{property.Name} property.");

        var info = GetInfo(property.GetAttributeBy<IcaoAttribute>(supp) ?? icao!, null);

        var known = typeof(Known<,>).MakeGenericType(typeof(R), property.PropertyType);

        return (Link<R>)Activator.CreateInstance(known, property, info, false)!;
    }
}
