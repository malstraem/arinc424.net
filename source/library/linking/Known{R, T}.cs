using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace Arinc424.Linking;

internal sealed class Known<R, T>(PropertyInfo property, KeyInfo info, bool isPolymorph) : Link<R>(property, info, isPolymorph)
    where R : Record424
    where T : Record424
{
    private readonly Type type = typeof(T);

    private readonly Action<R, T> set = property.GetSetMethod()!.CreateDelegate<Action<R, T>>();

    private BadKnown Bad(LinkError error, R record, string? key = null) => new()
    {
        Info = info,
        Property = property,
        Key = key,
        Type = type,
        Error = error,
        Record = record
    };

    internal override bool TryLink(
        R record,
        Unique unique,
        Meta424 meta,
        [NotNullWhen(false)] out Diagnostic? diagnostic)
    {
        var primary = meta.Keys[type]; /// guarantee by design

        if (!info.TryGetKey(record.Source!, primary, out string? key))
        {
            if (@null == NullabilityState.NotNull)
            {
                diagnostic = Bad(LinkError.Null, record);
                return false;
            }
            diagnostic = null;
            return true;
        }

        if (unique.TryGetRecords(type, out var records) && records.TryGetValue(key, out var @ref))
        {
            set(record, Unsafe.As<T>(@ref)); /// guarantee by design
            diagnostic = null;
            return true;
        }
        diagnostic = Bad(LinkError.KeyNotFound, record, key);
        return false;
    }
}
