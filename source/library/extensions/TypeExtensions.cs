using System.Diagnostics.CodeAnalysis;
using System.Reflection;

namespace Arinc424;

using Linking;
using Processing;

internal static class TypeExtensions
{
    internal static Type[] Decompose(
        this Type type,
        Supplement supp,
        out Relation[]? relations,
        out IPipeline[]? pipes)
    {
        Stack<Type> types = [];
        Stack<Relation> relationStack = [];
        Stack<IPipeline> pipeStack = [];

        Fill(type, supp);

        pipes = pipeStack.Count > 0 ? [.. pipeStack] : null;
        relations = relationStack.Count > 0 ? [.. relationStack] : null;

        return [.. types];

        void Fill(Type type, Supplement supp)
        {
            types.Push(type);

            foreach (var pipe in type.GetCustomAttributes<PipeAttribute>())
            {
                if (supp >= pipe.Start && supp <= pipe.End)
                    pipeStack.Push(pipe.GetPipeline(supp));
            }

            var relation = Relation.Create(type, supp);

            if (relation is not null)
                relationStack.Push(relation);

            var property = type.GetProperty(nameof(Record424<>.Sequence));

            if (property is null)
                return;

            Fill(property.PropertyType.GetElementType()!, supp);
        }
    }

    internal static bool TryKeyInfo(
        this Type type,
        Supplement supp,
        [NotNullWhen(true)] out KeyInfo? info)
    {
        var id = type.GetCustomAttributes<IdAttribute>().Where(x => x is not PortAttribute).BySupplement(supp);

        if (id is null)
        {
            info = null;
            return false;
        }
        info = id.GetInfo
        (
            type.GetAttributeBy<IcaoAttribute>(supp),
            type.GetAttributeBy<PortAttribute>(supp)
        );
        return true;
    }
}
