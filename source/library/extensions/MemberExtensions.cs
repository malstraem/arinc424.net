using System.Diagnostics.CodeAnalysis;
using System.Reflection;

namespace Arinc424;

#pragma warning disable IDE0074

internal static class MemberExtensions
{
    internal static bool TryAttribute<R, A>(
        this MemberInfo member,
        Supplement supp,
        [NotNullWhen(true)] out A? chosen
    )
        where R : Record424
        where A : SupplementAttribute
    {
        var attributes = member.GetCustomAttributes<A>();

        if (!attributes.Any())
        {
            chosen = null;
            return false;
        }

        List<A> target = [], nontarget = [];

        foreach (var attribute in attributes)
        {
            if (attribute.IsMatch<R>())
                target.Add(attribute);
            else if (!attribute.IsTarget)
                nontarget.Add(attribute);
        }
        chosen = (target is [] ? nontarget : target).BySupplement(supp);

        return chosen is not null;
    }

    internal static A? BySupplement<A>(this IEnumerable<A> attributes, Supplement supp)
        where A : SupplementAttribute
    {
        var attribute = attributes.FirstOrDefault(x => x.Start >= supp)
                     ?? attributes.LastOrDefault(x => x.Start < supp && x.End >= supp);

        return attribute;
    }

    internal static A? GetAttributeBy<A>(this MemberInfo member, Supplement supp)
        where A : SupplementAttribute
            => member.GetCustomAttributes<A>().BySupplement(supp);
}
