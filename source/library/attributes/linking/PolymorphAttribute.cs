using System.Reflection;

namespace Arinc424.Attributes;

using Linking;

/**<summary>
Specifies <see cref="IIdentity.Identifier"/> range for polymorphic relation.
</summary>
<inheritdoc/>*/
[AttributeUsage(AttributeTargets.Property, AllowMultiple = true)]
internal class PolymorphAttribute(int left, int right) : LinkAttribute(left, right)
{
    internal override Link<R> GetLink<R>(
        Supplement supp,
        PropertyInfo property,
        IcaoAttribute? icao,
        PortAttribute? port)
    {
        /// will never be thrown if integrity tests are passed
        var type = property.GetAttributeBy<TypeAttribute>(supp)
            ?? throw new Exception($"No '{nameof(TypeAttribute)}' was found for {typeof(R).Name}.{property.Name} property.");

        var info = GetInfo(property.GetAttributeBy<IcaoAttribute>(supp) ?? icao, port);

        var polymorph = typeof(Polymorph<,>).MakeGenericType(typeof(R), property.PropertyType);

        return (Link<R>)Activator.CreateInstance(polymorph, property, type, info)!;
    }
}
